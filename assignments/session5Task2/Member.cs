using session5Task2_GymManagementStudio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace session5Task2_GymManagementStudio
{
    internal class Member
{
        private int  Id{ get; set; }
        public string  Name{ get; set; }
        public int  Age{ get; set; } 
        public Gender  Gender_{ get; set; }
        public MembershipType  MembershipType_{ get; set; }
        public int  MembershipPrice{ get; set; }

        public  void setID(int id)
        {
            Id = id;
        }
        public  int getID()
        {
            return Id;
        }
        public  int calculatPrice()
        {
            return MembershipType_ == MembershipType.Standard ? 500 : 700;
          
        }
}
}
