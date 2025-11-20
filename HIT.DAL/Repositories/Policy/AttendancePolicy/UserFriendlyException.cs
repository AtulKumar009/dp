
namespace HIT.DAL.Repositories.Policy.AttendancePolicy
{
    [Serializable]
    internal class UserFriendlyException : Exception
    {
        private string v1;
        private int v2;

        public UserFriendlyException()
        {
        }

        public UserFriendlyException(string? message) : base(message)
        {
        }

        public UserFriendlyException(string v1, int v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }

        public UserFriendlyException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}