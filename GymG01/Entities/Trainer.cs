namespace GymG01.Entities
{
    public class Trainer : GymUser
    {
        internal object specailty;

        public string Specialty { get; set; } = string.Empty;
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}