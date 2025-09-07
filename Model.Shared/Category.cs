using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Model.Shared
{
    public class Category
    {
        public string CategoryID { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public int NumOfOfficerToBeVoted { get; set; } //blob
    }

    //public class CategoryTurnout
    //{
    //    public string voters { get; set; } = "";
    //    public string turnout { get; set; } = "";


    //}
}
