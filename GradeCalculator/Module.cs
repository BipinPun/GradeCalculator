namespace GradeCalculator
{
    public enum Classification
    {
        _1,   // >=70
        _21,  // >=60
        _22,  // >=50
        _3,   // >=40
        _U    // <40
    }

    internal class Module
    {
        public string Id = "Unknown";
        public string Title = "Untitled";
        public int Credits;
        public int Mark;

        // Constructor (as in your TVShow example)
        public Module(string id, string title, int credits, int mark)
        {
            this.Id = id;
            this.Title = title;
            this.Credits = credits;
            this.Mark = mark;
        }

        // Method to get classification based on the mark
        public Classification GetClassification()
        {
            if (Mark >= 70) return Classification._1;
            if (Mark >= 60) return Classification._21;
            if (Mark >= 50) return Classification._22;
            if (Mark >= 40) return Classification._3;
            return Classification._U;
        }

        // Override ToString for easy display
        public override string ToString()
        {
            return $"{Id} | {Title} | Credits: {Credits} | Mark: {Mark} | Class: {GetClassification()}";
        }
    }
}