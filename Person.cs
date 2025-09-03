using System;
using System.Linq;
namespace Ucu.Poo.Persons;

public class Person
{
    private string name;
    private string id;

    public string Name
    {
        get
        {
            return this.name;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                this.name = value;
            }
        }
    }

    public string Id
    {
        get { return this.id; }
        set
        {
            if (IdUtils.IdIsValid(value))
            {
                this.id = value;
            }
        }
    }


    public Person(string name, string id)
    {
        this.Name = name;
        this.Id = id;
    }

    public string IntroduceYourself()
    {
        return this.name + this.id;
    }
}