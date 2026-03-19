namespace ApiLabb.Models;

public class Person
{
    public int PersonId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int PhoneNumber { get; set; }

    public List<Interest> Interests { get; set; }
    public List<Link> Links { get; set; }
}