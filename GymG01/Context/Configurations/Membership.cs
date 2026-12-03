namespace GymG01.Contexts.Configurations
{
    public class Membership
    {
        internal readonly DateTime EndDate;
        internal int PlanId;

        public object CreatedAt { get; internal set; }
        public object? Id { get; internal set; }
    }
}