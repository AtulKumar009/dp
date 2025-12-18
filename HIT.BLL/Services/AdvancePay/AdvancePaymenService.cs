using HIT.BLL.Interfaces.AdvancePay;
using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.AdvancePay;
using HIT.Common.DTOs.ApprovalMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.StatusMaster;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.AdvancePay
{
    public class AdvancePaymentService : IAdvancePaymenService
    {
        private readonly IAdvancePaymentRepository _advancePaymentRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IGenericRequestService _genericRequestService;
        private readonly IApprovalMasterService _approvalMasterService;
        private readonly IStatusMasterRespository _statusMasterRepository;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IApprovalRuleService _approvalRuleService;
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;

        // ✅ Configuration Constants
        private const int STATUS_PENDING = 1;
        private const decimal MAX_ADVANCE_AMOUNT = 500000m; // ₹5,00,000
        private const decimal MIN_INSTALLMENT_AMOUNT = 100m; // ₹100
        private const int MAX_INSTALLMENTS = 36; // 3 years
        private const decimal CALCULATION_TOLERANCE = 0.01m;

        public AdvancePaymentService(
            IAdvancePaymentRepository advancePaymentRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IGenericRequestService genericRequestService,
            IApprovalMasterService approvalMasterService,
            IEmployeeRoleMappingService employeeRoleMappingService,
            IApprovalRuleService approvalRuleService,
            IApprovalRuleRoleService approvalRuleRoleService,
            IRequestTypeMasterService requestTypeMasterService,
            IStatusMasterRespository statusMasterRepository
        )
        {
            _advancePaymentRepository = advancePaymentRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _genericRequestService = genericRequestService;
            _approvalMasterService = approvalMasterService;
            _employeeRoleMappingService = employeeRoleMappingService;
            _approvalRuleService = approvalRuleService;
            _approvalRuleRoleService = approvalRuleRoleService;
            _requestTypeMasterService = requestTypeMasterService;
            _statusMasterRepository = statusMasterRepository;
        }

        public async Task UpdateSalaryLoanRepaymentAsync(int employeeId, int companyId, int month, int year)
        {
            // Calculate total loan deduction
            var advances = await _advancePaymentRepository.GetAllByEmployeeAsync(employeeId, companyId);

            var activeAdvances = advances
                .Where(a => a.IsActive && !a.IsFullyRepaid && a.RepaymentMode == "SalaryDeduction")
                .ToList();

            decimal totalDeduction = 0;

            foreach (var advance in activeAdvances)
            {
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advance.AdvancePaymentId);

                var dueInstallments = installments
                    .Where(i => i.IsActive
                        && (!i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount)
                        && i.DueDate.Year == year
                        && i.DueDate.Month == month)
                    .ToList();

                foreach (var installment in dueInstallments)
                {
                    decimal amountDue = installment.InstallmentAmount - (installment.PaidAmount ?? 0);
                    totalDeduction += amountDue;
                }
            }

            // Update CalculatedSalary table
            await _advancePaymentRepository.UpdateEmployeeSalaryLoanRepaymentAsync(
                employeeId,
                companyId,
                month,
                year,
                totalDeduction
            );

            Console.WriteLine($"[INFO] ✅ Updated salary loan repayment: EmployeeId={employeeId}, Month={month}/{year}, Amount=₹{totalDeduction:N2}");
        }
        // Add to AdvancePaymentService class (at the bottom)
        public async Task<decimal> GetMonthlyLoanDeductionAsync(int employeeId, int companyId, int month, int year)
        {
            // Get all active advances for this employee
            var advances = await _advancePaymentRepository.GetAllByEmployeeAsync(employeeId, companyId);

            var activeAdvances = advances
                .Where(a => a.IsActive && !a.IsFullyRepaid && a.RepaymentMode == "SalaryDeduction")
                .ToList();

            decimal totalDeduction = 0;

            foreach (var advance in activeAdvances)
            {
                // Get installments for this advance
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advance.AdvancePaymentId);

                // Find installments due this month
                var dueInstallments = installments
                    .Where(i => i.IsActive
                        && (!i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount)
                        && i.DueDate.Year == year
                        && i.DueDate.Month == month)
                    .ToList();

                foreach (var installment in dueInstallments)
                {
                    decimal amountDue = installment.InstallmentAmount - (installment.PaidAmount ?? 0);
                    totalDeduction += amountDue;
                }
            }

            Console.WriteLine($"[INFO] Total loan deduction for EmployeeId={employeeId}, Month={month}/{year}: ₹{totalDeduction:N2}");
            return totalDeduction;
        }

        public async Task<AdvancePaymentResponse> CreateAdvancePaymnetAsync(AdvancePaymentRequest request)
        {
            try
            {
                Console.WriteLine($"[INFO] CreateAdvancePaymnetAsync started for EmployeeId={request.EmployeeId}");

                int companyId = GetCurrentCompanyId();
                int currentUserId = GetCurrentUserId();

                // ✅ STEP 1: Validate and Calculate Installment Amount (Hybrid)
                decimal finalInstallmentAmount = await ValidateAndCalculateInstallmentAsync(request, companyId);

                // ✅ Validate RepaymentMode
                if (!new[] { "SalaryDeduction", "ManualPayment" }.Contains(request.RepaymentMode))
                {
                    throw new ArgumentException("RepaymentMode must be either 'SalaryDeduction' or 'ManualPayment'.");
                }

                int statusPendingId = await GetStatusIdAsync(companyId, "Pending");

                // ✅ STEP 2: Persist AdvancePayment
                var advancePayment = new DAL.Models.AdvancePay.AdvancePayment
                {
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    AdvancePaymentAmount = request.AdvancePaymentAmount,
                    AdvancePaymentType = request.AdvancePaymentType,
                    NoOfInstallments = request.NoOfInstallments,
                    InstallmentAmount = finalInstallmentAmount,
                    RepaymentStartDate = request.RepaymentStartDate,
                    BalanceAmount = request.AdvancePaymentAmount,
                    StatusId = statusPendingId,
                    Reason = request.Reason,
                    Comments = request.Comments,
                    SubmittedBy = currentUserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    RepaymentMode = request.RepaymentMode
                };

                int advancePaymentId = await _advancePaymentRepository.CreateAsync(advancePayment);
                Console.WriteLine($"[INFO] AdvancePayment created with ID: {advancePaymentId}");

                // ✅ STEP 3: Generate Installments (handle rounding in last installment)
                var installments = GenerateInstallments(
                    advancePaymentId,
                    request.AdvancePaymentAmount,
                    request.NoOfInstallments,
                    finalInstallmentAmount,
                    request.RepaymentStartDate,
                    statusPendingId
                );

                await _advancePaymentRepository.CreateInstallmentsAsync(installments);
                Console.WriteLine($"[INFO] Created {installments.Count} installments");

                // ✅ STEP 4: Create Generic Request (Approval Engine)
                int requestTypeId = await ResolveRequestTypeIdAsync(companyId, "AdvancePayment", "ADVANCEPAY");

                var genericReq = await _genericRequestService.CreateGenericRequestAsync(
                    new HIT.Common.DTOs.ApprovalEngine.GenericRequestMasterRequest
                    {
                        RequestTypeId = requestTypeId,
                        StatusId = statusPendingId,
                        ReferenceId = advancePaymentId, // ✅ Link to AdvancePayment
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    });

                Console.WriteLine($"[INFO] GenericRequest created with ID: {genericReq.GenericRequestId}");

                // ✅ STEP 5: Determine Approvers
                var finalApprovers = await DetermineApproversAsync(request, companyId);

                // ✅ STEP 6: Create ApprovalMaster Entries
                foreach (var (approverId, _) in finalApprovers)
                {
                    await _approvalMasterService.CreateApprovalMaster(
                        new HIT.Common.DTOs.ApprovalEngine.ApprovalMasterRequest
                        {
                            GenericRequestId = genericReq.GenericRequestId,
                            ApproverId = approverId,
                            StatusId = statusPendingId,
                            Comments = null,
                            CreatedOn = DateTime.UtcNow,
                            IsActive = true
                        });
                    Console.WriteLine($"[INFO] Created approval for ApproverId: {approverId}");
                }

                // ✅ STEP 7: Return Response
                return new AdvancePaymentResponse
                {
                    AdvancePaymentId = advancePaymentId,
                    EmployeeId = request.EmployeeId,
                    AdvancePaymentAmount = request.AdvancePaymentAmount,
                    AdvancePaymentType = request.AdvancePaymentType,
                    NoOfInstallments = request.NoOfInstallments,
                    InstallmentAmount = finalInstallmentAmount,
                    RepaymentStartDate = request.RepaymentStartDate,
                    BalanceAmount = request.AdvancePaymentAmount,
                    StatusId = statusPendingId,
                    Reason = request.Reason,
                    Comments = request.Comments,
                    SubmittedBy = currentUserId,
                    CreatedOn = advancePayment.CreatedOn,
                    UpdatedOn = advancePayment.UpdatedOn,
                    IsActive = true,
                    RepaymentMode = request.RepaymentMode,
                    Installments = installments.Select(i => new AdvancePaymentInstallmentResponse
                    {
                        InstallmentId = i.InstallmentId,
                        AdvancePaymentId = i.AdvancePaymentId,
                        InstallmentNumber = i.InstallmentNumber,
                        InstallmentAmount = i.InstallmentAmount,
                        DueDate = i.DueDate,
                        StatusId = i.StatusId,
                        CreatedOn = i.CreatedOn,
                        IsActive = i.IsActive
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateAdvancePaymnetAsync failed: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[INNER EXCEPTION] {ex.InnerException.Message}");
                }
                throw;
            }
        }

        // ========== HYBRID VALIDATION & CALCULATION ==========
        private async Task<decimal> ValidateAndCalculateInstallmentAsync(AdvancePaymentRequest request, int companyId)
        {
            Console.WriteLine("[INFO] Starting hybrid validation and calculation");

            // ✅ 1. Basic Validations
            if (request.AdvancePaymentAmount <= 0)
                throw new ArgumentException("Advance payment amount must be greater than zero.");

            if (request.NoOfInstallments <= 0)
                throw new ArgumentException("Number of installments must be at least 1.");

            // ✅ 2. Policy Validations
            if (request.AdvancePaymentAmount > MAX_ADVANCE_AMOUNT)
            {
                throw new ArgumentException(
                    $"Advance amount ₹{request.AdvancePaymentAmount:N2} exceeds maximum allowed ₹{MAX_ADVANCE_AMOUNT:N2}."
                );
            }

            if (request.NoOfInstallments > MAX_INSTALLMENTS)
            {
                throw new ArgumentException(
                    $"Number of installments ({request.NoOfInstallments}) exceeds maximum allowed ({MAX_INSTALLMENTS})."
                );
            }

            // ✅ 3. Date Validation
            if (request.RepaymentStartDate < DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Repayment start date cannot be in the past.");
            }

            // ✅ 4. Check Existing Pending Advances
            // 1️⃣ First, get the rejected status ID dynamically
            int rejectedStatusId = await GetStatusIdAsync(companyId, "Rejected");

            // 2️⃣ Then, filter out rejected advances when checking pending ones
            var existingAdvances = await _advancePaymentRepository.GetAllByEmployeeAsync(request.EmployeeId, companyId);

            var pendingAdvances = existingAdvances
                .Where(a => a.IsActive
                            && !a.IsFullyRepaid
                            && a.BalanceAmount > 0
                            && a.StatusId != rejectedStatusId) // ignore rejected advances
                .ToList();

            if (pendingAdvances.Any())
            {
                decimal totalPendingBalance = pendingAdvances.Sum(a => a.BalanceAmount);
                throw new InvalidOperationException(
                    $"Employee has pending advance balance of ₹{totalPendingBalance:N2}. " +
                    $"Please clear existing advances before requesting a new one."
                );
            }

            // ✅ 5. HYBRID: Validate or Calculate Installment Amount
            decimal finalInstallmentAmount;

            if (request.InstallmentAmount.HasValue && request.InstallmentAmount.Value > 0)
            {
                // ✅ User provided installment amount - VALIDATE it
                Console.WriteLine($"[INFO] User provided InstallmentAmount: ₹{request.InstallmentAmount.Value:N2}");

                decimal providedTotal = request.InstallmentAmount.Value * request.NoOfInstallments;
                decimal difference = Math.Abs(providedTotal - request.AdvancePaymentAmount);

                if (difference > CALCULATION_TOLERANCE)
                {
                    throw new ArgumentException(
                        $"Installment calculation mismatch: " +
                        $"{request.NoOfInstallments} installments × ₹{request.InstallmentAmount.Value:N2} = ₹{providedTotal:N2}, " +
                        $"but advance amount is ₹{request.AdvancePaymentAmount:N2}. " +
                        $"Difference: ₹{difference:N2}. These must match within ₹{CALCULATION_TOLERANCE:N2}."
                    );
                }

                if (request.InstallmentAmount.Value < MIN_INSTALLMENT_AMOUNT)
                {
                    throw new ArgumentException(
                        $"Installment amount ₹{request.InstallmentAmount.Value:N2} is below minimum ₹{MIN_INSTALLMENT_AMOUNT:N2}."
                    );
                }

                finalInstallmentAmount = request.InstallmentAmount.Value;
                Console.WriteLine($"[INFO] ✅ Validated user-provided installment amount: ₹{finalInstallmentAmount:N2}");
            }
            else
            {
                // ✅ User did NOT provide installment amount - AUTO-CALCULATE it
                Console.WriteLine("[INFO] InstallmentAmount not provided. Auto-calculating...");

                finalInstallmentAmount = Math.Round(
                    request.AdvancePaymentAmount / request.NoOfInstallments,
                    2,
                    MidpointRounding.AwayFromZero
                );

                if (finalInstallmentAmount < MIN_INSTALLMENT_AMOUNT)
                {
                    throw new ArgumentException(
                        $"Calculated installment amount ₹{finalInstallmentAmount:N2} is below minimum ₹{MIN_INSTALLMENT_AMOUNT:N2}. " +
                        $"Please reduce number of installments or increase advance amount."
                    );
                }

                Console.WriteLine($"[INFO] ✅ Auto-calculated installment amount: ₹{finalInstallmentAmount:N2}");
            }

            return finalInstallmentAmount;
        }

        // ========== GENERATE INSTALLMENTS ==========
        private List<DAL.Models.AdvancePay.AdvancePaymentInstallment> GenerateInstallments(
            int advancePaymentId,
            decimal totalAmount,
            int numberOfInstallments,
            decimal installmentAmount,
            DateTime startDate,
            int statusId)
        {
            var installments = new List<DAL.Models.AdvancePay.AdvancePaymentInstallment>();

            // Calculate what the total would be with equal installments
            decimal calculatedTotal = installmentAmount * (numberOfInstallments - 1);
            decimal lastInstallmentAmount = totalAmount - calculatedTotal;

            // Ensure last installment is reasonable
            if (lastInstallmentAmount <= 0 || lastInstallmentAmount > installmentAmount * 2)
            {
                // Fallback: distribute evenly and adjust last one
                lastInstallmentAmount = totalAmount - (installmentAmount * (numberOfInstallments - 1));
            }

            for (int i = 0; i < numberOfInstallments; i++)
            {
                decimal currentInstallmentAmount = (i == numberOfInstallments - 1)
                    ? lastInstallmentAmount
                    : installmentAmount;

                installments.Add(new DAL.Models.AdvancePay.AdvancePaymentInstallment
                {
                    AdvancePaymentId = advancePaymentId,
                    InstallmentNumber = i + 1,
                    InstallmentAmount = currentInstallmentAmount,
                    DueDate = startDate.AddMonths(i),
                    StatusId = statusId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                });

                Console.WriteLine(
                    $"[INFO] Installment {i + 1}: ₹{currentInstallmentAmount:N2}, " +
                    $"Due: {startDate.AddMonths(i):yyyy-MM-dd}"
                );
            }

            // Verify total
            decimal totalGenerated = installments.Sum(inst => inst.InstallmentAmount);
            Console.WriteLine($"[INFO] Total installments: ₹{totalGenerated:N2}, Expected: ₹{totalAmount:N2}");

            if (Math.Abs(totalGenerated - totalAmount) > CALCULATION_TOLERANCE)
            {
                throw new InvalidOperationException(
                    $"Installment generation error: Total ₹{totalGenerated:N2} doesn't match advance ₹{totalAmount:N2}"
                );
            }

            return installments;
        }

        // ========== DETERMINE APPROVERS ==========
        private async Task<List<(int approverId, int sequence)>> DetermineApproversAsync(
            AdvancePaymentRequest request,
            int companyId)
        {
            var rules = await _approvalRuleService.GetAllAprovalRuleAsync();
            var advanceRule = rules
                .Where(r => r.CompanyId == companyId)
                .FirstOrDefault(r => r.RequestType.Equals("AdvancePayment", StringComparison.OrdinalIgnoreCase));

            if (advanceRule == null)
                throw new InvalidOperationException("Approval Rule for 'AdvancePayment' is not configured.");

            var finalApprovers = new List<(int approverId, int sequence)>();

            if (advanceRule.AllowCustomApprover && request.CustomApproverIds != null && request.CustomApproverIds.Any())
            {
                int seq = 1;
                foreach (var id in request.CustomApproverIds.Distinct())
                    finalApprovers.Add((id, seq++));
            }
            else
            {
                var ruleRoles = await _approvalRuleRoleService.GetAllAprovalRuleAsync();
                var rolesForRule = ruleRoles
                    .Where(x => x.CompanyId == companyId && x.RuleId == advanceRule.RuleId)
                    .OrderBy(x => x.SequenceOrder)
                    .ToList();

                var roleMappings = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync();

                foreach (var rr in rolesForRule)
                {
                    var approversInRole = roleMappings
                        .Where(m => m.CompanyId == companyId && m.RoleId == rr.RoleId)
                        .Select(m => m.EmployeeId)
                        .Distinct()
                        .ToList();

                    if (!approversInRole.Any())
                    {
                        throw new InvalidOperationException(
                            $"No approvers mapped for RoleId={rr.RoleId} (Sequence={rr.SequenceOrder})."
                        );
                    }

                    foreach (var approverId in approversInRole)
                        finalApprovers.Add((approverId, rr.SequenceOrder));
                }
            }

            // Remove duplicates and self-approval
            var dedup = finalApprovers
                .Where(t => t.approverId != request.EmployeeId)
                .GroupBy(t => t.approverId)
                .Select(g => (approverId: g.Key, sequence: g.Min(x => x.sequence)))
                .OrderBy(x => x.sequence)
                .ToList();

            if (!dedup.Any())
                throw new InvalidOperationException("No valid approvers resolved for this request.");

            return dedup;
        }

        // ========== HELPER METHODS ==========
        private async Task<int> GetStatusIdAsync(int companyId, string statusName)
        {
            var statuses = await _statusMasterRepository.GetAllStatusesAsync(companyId);
            var status = statuses.FirstOrDefault(s =>
                s.StatusName.Equals(statusName, StringComparison.OrdinalIgnoreCase));

            if (status == null)
                throw new InvalidOperationException($"Status '{statusName}' not found for company {companyId}.");

            return status.StatusId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        private async Task<int> ResolveRequestTypeIdAsync(int companyId, string typeName, string typeCodeFallback = null)
        {
            var types = await _requestTypeMasterService.GetAllRequestTypesAsync();

            var byName = types.FirstOrDefault(t =>
                t.CompanyId == companyId &&
                t.RequestTypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase));

            if (byName != null) return byName.RequestTypeId;

            if (!string.IsNullOrWhiteSpace(typeCodeFallback))
            {
                var byCode = types.FirstOrDefault(t =>
                    t.CompanyId == companyId &&
                    string.Equals(t.RequestTypeCode, typeCodeFallback, StringComparison.OrdinalIgnoreCase));
                if (byCode != null) return byCode.RequestTypeId;
            }

            // Still missing → create automatically

            var newType = await _requestTypeMasterService.CreateRequestTypeAsync(new RequestTypeMasterRequest
            {

                RequestTypeName = typeName,
                RequestTypeCode = typeCodeFallback ?? typeName.ToUpper(),

            });

            return newType.RequestTypeId;
        }

        public async Task<List<int>> GetApproversByAdvancePaymentIdAsync(int advancePaymentId)
        {
            return (await _advancePaymentRepository.GetApproversByAdvancePaymentIdAsync(advancePaymentId)).ToList();
        }

        public async Task<List<AdvancePaymentResponse>> GetAllAdvancePaymentByEmployeeIdAsync(int? employeeId)
        {
            if (!employeeId.HasValue)
                throw new ArgumentNullException(nameof(employeeId));

            int companyId = GetCurrentCompanyId();
            var payments = await _advancePaymentRepository.GetAllByEmployeeAsync(employeeId.Value, companyId);

            var responses = new List<AdvancePaymentResponse>();

            foreach (var p in payments)
            {
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(p.AdvancePaymentId);

                responses.Add(new AdvancePaymentResponse
                {
                    AdvancePaymentId = p.AdvancePaymentId,
                    EmployeeId = p.EmployeeId,
                    AdvancePaymentAmount = p.AdvancePaymentAmount,
                    AdvancePaymentType = p.AdvancePaymentType,
                    NoOfInstallments = p.NoOfInstallments,
                    InstallmentAmount = p.InstallmentAmount,
                    RepaymentStartDate = p.RepaymentStartDate,
                    RepaymentEndDate = p.RepaymentEndDate,
                    AmountRepaid = (decimal)p.AmountRepaid,
                    BalanceAmount = p.BalanceAmount,
                    IsFullyRepaid = p.IsFullyRepaid,
                    StatusId = p.StatusId,
                    Reason = p.Reason,
                    Comments = p.Comments,
                    ApprovedBy = (await _advancePaymentRepository.GetApproversByAdvancePaymentIdAsync(p.AdvancePaymentId))
                        .Distinct()
                        .ToList(),
                    SubmittedBy = p.SubmittedBy,
                    CreatedOn = p.CreatedOn,
                    UpdatedOn = p.UpdatedOn,
                    IsActive = p.IsActive,
                    Installments = installments.Select(i => new AdvancePaymentInstallmentResponse
                    {
                        InstallmentId = i.InstallmentId,
                        AdvancePaymentId = i.AdvancePaymentId,
                        InstallmentNumber = i.InstallmentNumber,
                        InstallmentAmount = i.InstallmentAmount,
                        DueDate = i.DueDate,
                        PaidDate = i.PaidDate,
                        PaidAmount = (decimal)i.PaidAmount,
                        StatusId = i.StatusId,
                        Comments = i.Comments,
                        CreatedOn = i.CreatedOn,
                        UpdatedOn = i.UpdatedOn,
                        IsActive = i.IsActive
                    }).ToList()
                });
            }

            return responses;
        }

        // ========== PAYMENT METHODS ==========

        public async Task<PaymentResponse> PayInstallmentAsync(PayInstallmentRequest request)
        {
            try
            {
                Console.WriteLine($"[INFO] PayInstallmentAsync started for InstallmentId={request.InstallmentId}");

                int companyId = GetCurrentCompanyId();

                // ✅ 1. Get installment details
                var installment = await _advancePaymentRepository.GetInstallmentByIdAsync(request.InstallmentId);
                if (installment == null)
                    throw new KeyNotFoundException($"Installment with ID {request.InstallmentId} not found.");

                // ✅ 2. Validate payment amount
                if (request.PaidAmount <= 0)
                    throw new ArgumentException("Payment amount must be greater than zero.");

                if (request.PaidAmount > installment.InstallmentAmount)
                {
                    throw new ArgumentException(
                        $"Payment amount ₹{request.PaidAmount:N2} exceeds installment amount ₹{installment.InstallmentAmount:N2}."
                    );
                }

                // ✅ 3. Check if already paid
                if (installment.PaidAmount.HasValue && installment.PaidAmount.Value >= installment.InstallmentAmount)
                {
                    throw new InvalidOperationException(
                        $"Installment #{installment.InstallmentNumber} is already fully paid."
                    );
                }

                // ✅ 4. Update installment
                int statusPaidId = await GetStatusIdAsync(companyId, "Paid");

                installment.PaidAmount = (installment.PaidAmount ?? 0) + request.PaidAmount;
                installment.PaidDate = request.PaidDate ?? DateTime.UtcNow;
                installment.StatusId = statusPaidId;
                installment.PaymentMethod = "ManualPayment";
                installment.Comments = request.Comments;
                installment.UpdatedOn = DateTime.UtcNow;

                await _advancePaymentRepository.UpdateInstallmentAsync(installment);
                Console.WriteLine($"[INFO] ✅ Installment #{installment.InstallmentNumber} updated with payment ₹{request.PaidAmount:N2}");

                // ✅ 5. Update main advance payment balance
                var advancePayment = await _advancePaymentRepository.GetByIdAsync(installment.AdvancePaymentId);
                if (advancePayment == null)
                    throw new KeyNotFoundException($"AdvancePayment with ID {installment.AdvancePaymentId} not found.");

                decimal newAmountRepaid = (advancePayment.AmountRepaid ?? 0) + request.PaidAmount;
                decimal newBalance = advancePayment.AdvancePaymentAmount - newAmountRepaid;
                bool isFullyRepaid = newBalance <= 0;

                await _advancePaymentRepository.UpdateAdvancePaymentBalanceAsync(
                    installment.AdvancePaymentId,
                    newAmountRepaid,
                    Math.Max(0, newBalance),
                    isFullyRepaid
                );

                return new PaymentResponse
                {
                    Success = true,
                    Message = $"Payment of ₹{request.PaidAmount:N2} successfully recorded for installment #{installment.InstallmentNumber}",
                    AmountPaid = request.PaidAmount,
                    RemainingBalance = Math.Max(0, newBalance),
                    IsFullyRepaid = isFullyRepaid,
                    InstallmentsPaid = new List<InstallmentPaymentDetail>
            {
                new InstallmentPaymentDetail
                {
                    InstallmentId = installment.InstallmentId,
                    InstallmentNumber = installment.InstallmentNumber,
                    PaidAmount = request.PaidAmount,
                    PaidDate = installment.PaidDate.Value,
                    Status = "Paid"
                }
            }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] PayInstallmentAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<PaymentResponse> PayAdvanceAsync(PayAdvanceRequest request)
        {
            try
            {
                Console.WriteLine($"[INFO] PayAdvanceAsync started for AdvancePaymentId={request.AdvancePaymentId}");

                int companyId = GetCurrentCompanyId();

                // ✅ 1. Get advance payment details
                var advancePayment = await _advancePaymentRepository.GetByIdAsync(request.AdvancePaymentId);
                if (advancePayment == null)
                    throw new KeyNotFoundException($"AdvancePayment with ID {request.AdvancePaymentId} not found.");

                // ✅ 2. Validate payment
                if (request.PaymentAmount <= 0)
                    throw new ArgumentException("Payment amount must be greater than zero.");

                if (advancePayment.IsFullyRepaid)
                    throw new InvalidOperationException("Advance is already fully repaid.");

                if (request.PaymentAmount > advancePayment.BalanceAmount)
                {
                    throw new ArgumentException(
                        $"Payment amount ₹{request.PaymentAmount:N2} exceeds remaining balance ₹{advancePayment.BalanceAmount:N2}."
                    );
                }

                // ✅ 3. Get pending installments
                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(request.AdvancePaymentId);
                var pendingInstallments = installments
                    .Where(i => !i.PaidAmount.HasValue || i.PaidAmount.Value < i.InstallmentAmount)
                    .OrderBy(i => i.InstallmentNumber)
                    .ToList();

                if (!pendingInstallments.Any())
                    throw new InvalidOperationException("No pending installments found.");

                // ✅ 4. Distribute payment across installments (oldest first)
                decimal remainingPayment = request.PaymentAmount;
                var paidInstallments = new List<InstallmentPaymentDetail>();
                int statusPaidId = await GetStatusIdAsync(companyId, "Paid");
                int statusPartialId = await GetStatusIdAsync(companyId, "Partial");

                foreach (var installment in pendingInstallments)
                {
                    if (remainingPayment <= 0) break;

                    decimal currentPaid = installment.PaidAmount ?? 0;
                    decimal amountDue = installment.InstallmentAmount - currentPaid;
                    decimal paymentForThis = Math.Min(amountDue, remainingPayment);

                    installment.PaidAmount = currentPaid + paymentForThis;
                    installment.PaidDate = request.PaymentDate ?? DateTime.UtcNow;
                    installment.StatusId = (installment.PaidAmount >= installment.InstallmentAmount)
                        ? statusPaidId
                        : statusPartialId;
                    installment.PaymentMethod = "ManualPayment";
                    installment.Comments = request.Comments ?? $"Payment of ₹{paymentForThis:N2}";
                    installment.UpdatedOn = DateTime.UtcNow;

                    // ✅ Mark installment active when paid or partially paid
                    installment.IsActive = true;

                    await _advancePaymentRepository.UpdateInstallmentAsync(installment);

                    paidInstallments.Add(new InstallmentPaymentDetail
                    {
                        InstallmentId = installment.InstallmentId,
                        InstallmentNumber = installment.InstallmentNumber,
                        PaidAmount = paymentForThis,
                        PaidDate = installment.PaidDate.Value,
                        Status = installment.PaidAmount >= installment.InstallmentAmount ? "Paid" : "Partial"
                    });

                    remainingPayment -= paymentForThis;
                    Console.WriteLine($"[INFO] ✅ Paid ₹{paymentForThis:N2} toward installment #{installment.InstallmentNumber}");
                }

                // ✅ 5. Update main advance balance
                decimal newAmountRepaid = (advancePayment.AmountRepaid ?? 0) + request.PaymentAmount;
                decimal newBalance = advancePayment.AdvancePaymentAmount - newAmountRepaid;
                bool isFullyRepaid = newBalance <= 0;

                await _advancePaymentRepository.UpdateAdvancePaymentBalanceAsync(
                    request.AdvancePaymentId,
                    newAmountRepaid,
                    Math.Max(0, newBalance),
                    isFullyRepaid
                );

                // ✅ 6. Mark parent AdvancePayment active when any payment occurs
                await _advancePaymentRepository.MarkAdvanceAsActiveAsync(request.AdvancePaymentId);

                // ✅ 7. Optional: if fully repaid, also log that status
                if (isFullyRepaid)
                    Console.WriteLine($"[INFO] AdvancePaymentId={request.AdvancePaymentId} is now fully repaid and active.");

                // ✅ 8. Return response
                return new PaymentResponse
                {
                    Success = true,
                    Message = $"Payment of ₹{request.PaymentAmount:N2} successfully applied across {paidInstallments.Count} installment(s)",
                    AmountPaid = request.PaymentAmount,
                    RemainingBalance = Math.Max(0, newBalance),
                    IsFullyRepaid = isFullyRepaid,
                    InstallmentsPaid = paidInstallments
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] PayAdvanceAsync failed: {ex.Message}");
                throw;
            }
        }


        public async Task<AdvancePaymentResponse> GetAdvancePaymentDetailsAsync(int advancePaymentId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var payment = await _advancePaymentRepository.GetByIdAsync(advancePaymentId);

                if (payment == null)
                    throw new KeyNotFoundException($"AdvancePayment with ID {advancePaymentId} not found.");

                var installments = await _advancePaymentRepository.GetInstallmentsByPaymentIdAsync(advancePaymentId);

                return new AdvancePaymentResponse
                {
                    AdvancePaymentId = payment.AdvancePaymentId,
                    EmployeeId = payment.EmployeeId,
                    AdvancePaymentAmount = payment.AdvancePaymentAmount,
                    AdvancePaymentType = payment.AdvancePaymentType,
                    NoOfInstallments = payment.NoOfInstallments,
                    InstallmentAmount = payment.InstallmentAmount,
                    RepaymentStartDate = payment.RepaymentStartDate,
                    RepaymentEndDate = payment.RepaymentEndDate,
                    AmountRepaid = payment.AmountRepaid ?? 0,
                    BalanceAmount = payment.BalanceAmount,
                    IsFullyRepaid = payment.IsFullyRepaid,
                    StatusId = payment.StatusId,
                    Reason = payment.Reason,
                    Comments = payment.Comments,
                    RepaymentMode = payment.RepaymentMode,
                    ApprovedBy = (await _advancePaymentRepository.GetApproversByAdvancePaymentIdAsync(advancePaymentId))
                        .Distinct()
                        .ToList(),
                    SubmittedBy = payment.SubmittedBy,
                    CreatedOn = payment.CreatedOn,
                    UpdatedOn = payment.UpdatedOn,
                    IsActive = payment.IsActive,
                    Installments = installments.Select(i => new AdvancePaymentInstallmentResponse
                    {
                        InstallmentId = i.InstallmentId,
                        AdvancePaymentId = i.AdvancePaymentId,
                        InstallmentNumber = i.InstallmentNumber,
                        InstallmentAmount = i.InstallmentAmount,
                        DueDate = i.DueDate,
                        PaidDate = i.PaidDate,
                        PaidAmount = i.PaidAmount ?? 0,
                        StatusId = i.StatusId,
                        PaymentMethod = i.PaymentMethod,
                        Comments = i.Comments,
                        CreatedOn = i.CreatedOn,
                        UpdatedOn = i.UpdatedOn,
                        IsActive = i.IsActive
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAdvancePaymentDetailsAsync failed: {ex.Message}");
                throw;
            }
        }

    }
}
