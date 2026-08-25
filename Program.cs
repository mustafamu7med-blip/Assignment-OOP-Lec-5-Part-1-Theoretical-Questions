using System.Threading.Channels;

namespace Assignment_OOP_Lec_5_Part_1_Theoretical_Questions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1) Object Copying

            //A) Both Variables Point To The Same Object In Memory.

            //B) No. Assigning One Object Variable To Another Does Not Create A New Object — It Just Copies The Reference.

            /*C) When Copying The Object Itself, A New, Independent Object Is Created In Memory With Its Own Copy Of The Values. Changes To The New Object Don't Affect The Original.

                 When Copying An Object's Reference, No New Object Is Created — Only The Address Is Copied, So Both Variables Point To The Same Object In Memory. Any Change Made Through One Is Reflected Through The Other.    
            */
            #endregion

            #region Q2) Shallow Copy vs Deep Copy

            //A) A Shallow Copy Creates A New Object And Copies All Value-Type Fields For Reference-Type Fields, Only The References (Link) Are Copied - Both Objects Point To The Same Nested Objects.

            //B) A Deep Copy A New Object And Recursively Copies All Nested Objects. The Original And The Copy Are Completely Independent.

            //C) When A Shallow Copy Is Created, Reference-Type Members Are Not Duplicated — Only The Reference (Pointer/Address) Is Copied, Not The Object It Points To. 

            //D) When A Deep Copy Is Created, Reference-Type Members Are Duplicated — A Completely New, Independent Copy Of The Referenced Object Is Created In Memory, Not Just The Reference.

            //E) When An Object Contains A Mutable Reference-Type Member (Like A List, Array, Or Nested Object) That You Need To Modify Independently In The Copy Without Affecting The Original.

            #endregion

            #region Q3) Static Members

            /*
              A) A Static Field Belongs To The Class Itself, Not To Any Individual Object. There Is Only One Copy Of A Static Field, Shared Across All Instances Of The Class.

                 An Instance Field, On The Other Hand, Belongs To Each Individual Object. Every Instance Gets Its Own Separate Copy, So Changes Made To One Object's Instance Field Do Not Affect Other Objects. 
            */

            /*
              B) A Static Method Belongs To The Class Itself Rather Than To Any Specific Object, And It Can Be Called Directly Using The Class Name Without Creating An Instance.

                 No, A Static Method Cannot Directly Access Instance Members(Instance Fields Or Instance Methods).
            */

            //C) A Static Constructor Is A Special Constructor Used To Initialize Static Members Of A Class. It Has No Access Modifier, Takes No Parameters, And Cannot Be Overloaded — A Class Can Have Only One Static Constructor.

            /*
              D) A Static Class Is A Class That Cannot Be Instantiated And Is Meant To Contain Only Static Members. It Is Declared Using The Static Keyword On The Class Itself.

                 No, You Cannot Create An Object From A Static Class. Attempting To Do So Results In A Compile-Time Error. Static Classes Are Sealed Implicitly And Cannot Have Instance Constructors — Only A Static Constructor Is Allowed.

            */
            #endregion

            #region Q4) Extension Methods

            //A) Extension Methods Let You "Add" New Methods To Existing Types Without Modifying The Original Type Or Creating A New Derived Type.

            //B) The This Keyword Must Be Used Before The First Parameter Of An Extension Method. It Specifies The Type That The Method Extends, Allowing The Method To Be Called As If It Were An Instance Method On That Type.

            //C) An Extension Method Must Be Declared Inside A Static Class, And The Method Itself Must Also Be Static.

            //D) No. An Extension Method Cannot Access Private (Or Protected) Members Of The Class It Extends.

            #endregion

            #region Q5) Partial Classes & Partial Methods

            //A) A Partial Class Allows You To Split The Definition Of A Class Into Multiple Files. All Parts Are Combined By The Compiler Into A Single Class.

            /*B) 
                 *To Organize Large Classes Across Multiple Files.
                 *To Separate Auto-Generated Code From Custom Code.
                 *To Allow Different Team Members Or Tools To Extend A Class Without Modifying The Original File.
                 *To Improve Maintainability And Readability.
            */

            //C) Is A Method Declaration Without An Implementation In The Class. It Can Be Optionally Implemented In Another Part.

            //D) If A Declared Partial Method Has No Implementation, The Compiler Removes All Calls To It — The Method Signature And Every Invocation Of It Are Silently Stripped Out At Compile Time, As If They Never Existed. This Results In No Compile-Time Error.

            #endregion
        }
    }
}
