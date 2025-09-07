using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Model.Shared
{
    public class Candidate
    {
        public string CandidateID { get; set; } = "";
        public string CandidateName { get; set; } = "";
        public int CanNo { get; set; }
        public string CategoryID { get; set; }
        public string CategoryName { get; set; } = "";
        public byte[] Image { get; set; }

        string img64 = "";
        public string Img64
        {

            get
            {
                img64 = $"data:image/bmp;base64,{Convert.ToBase64String(Image)}";
                return img64;
            }


            set
            {
                img64 = value;
            }

        }
    }

    public class CandidateResults
    {
        public string CategoryName { get; set; } = "";
        public string CandidateID { get; set; } = "";
       
        public int CanNo { get; set; }
        public string Name { get; set; } = "";

        public byte[] Image { get; set; }

        public string Total { get; set; } = "";

        string img64 = "";
        public string Img64
        {

            get
            {
                img64 = $"data:image/bmp;base64,{Convert.ToBase64String(Image)}";
                return img64;
            }


            set
            {
                img64 = value;
            }

        }
    }
}
