using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Models
{
    public class Attributes
    {
        public Dictionary<string, double> emotion { get; set; }
        public Age age { get; set; }
        public Gender gender { get; set; }
    }

    public class Age
    {
        public int value { get; set; }
    }

    public class Gender
    {
        public string value { get; set; }
    }

    public class Face
    {
        public Attributes attributes { get; set; }
    }

    public class FaceApiResponse
    {
        public List<Face> faces { get; set; }
    }
}
