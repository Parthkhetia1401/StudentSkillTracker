namespace GandmaroKA.Models
{
    public class StudentSkill
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SkillId { get; set; }
        public string Level { get; set; }
    }
}
