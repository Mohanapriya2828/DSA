namespace ElectionDPProject.Model
{
    public class Candidate
    {
        public string Division { get; set; }
        public int Ward { get; set; }
        public int CandidateNo { get; set; }
        public string CandidateName { get; set; }
        public string PartyName { get; set; }
        public int Votes { get; set; }
        public int Cost { get; set; } 
    }
}
