namespace Assigmnet05OOP_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            #region Question01
            /* an interface in C# is a contract that contain method signatures , 
             * its like a rule book, and each class that sign this contract 
             * should implement the methods whose signatures are in the interface */
            /* enables multiple inheritence and polymorphism without inheritance and 
             * remove tightly coupling between classes */

            #endregion

            #region Question02

            /*  
             *  
             
                a) - with this design we can not give the function Greet() different behavior
                b) - to fix this we have to make explicit interface implementation as : 
                    public void IEnglishSpeaker.Greet() {
                            
                    }
                   public void IArabicSpeaker.Greet() {
                        

                    }

                c) i can not call it directly as this translator.Greet(); this will 
                    give a compiler error as it will got confused so i must do 
                    explicit casting as : 
                    
                    ((IEnglishSpeaker)translator).Greet(); 
                    ((IArabicSpeaker)translator).Greet(); 
             
             
             
             
             */

            #endregion

            #region Question03
            /* shallow copy : copies the reference types but still the two objects 
             * point to the same location if the objects contains reference types 
             * so a new outer object is created but for the reference types inside 
             * still point to the same objects
             * 
             * deep copy : its like making a completely new object so 
             * the value types are copied independetly like the shallwo copy 
             * but for reference types inside new objects are created so modification 
             * in one not affect the other. */


            #endregion

            #region Question04

            //Employee e1 = new Employee("Manager", new Department("IT"));
            //Employee e2 = e1.ShallowCopy();

            //e2.Title = "Senior";
            //Console.WriteLine(e1.Title);
            //Console.WriteLine(e2.Title);

            //e2.Dept.Name = "Dev";
            //Console.WriteLine(e1.Dept);
            //Console.WriteLine(e2.Dept);
            /* The shallow copy do not create a new object for the reference types inside. */


            #endregion


        }
    }
}
