public class Student : Person
{
    public string Department;
    public double Mark1;
    public double Mark2;
    public double Mark3;
    
    public Student (string department, double mark1, double mark2, double mark3, int id, string name): base (id, name)
    {

        Department = department;
        Mark1 = mark1;
        Mark2 = mark2;
        Mark3 = mark3;

    }
    public double CalculateAvg(double Mark1, double Mark2, double Mark3)
    {  
       double avg = ((Mark1+Mark2+Mark3)/3);
       return avg;
    }


public override string GetDetails()
{
//CalculateAvg();

return $"id:{Id}, name:{Name}, department:{Department}";



}

public override string ToString()
{
 
return GetDetails();

}



}