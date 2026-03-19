namespace ApiLabb.Models;

public class Interest
{
    public int InterestId { get; set; }
    public string InterestName { get; set; }
    public string InterestDescription { get; set; }

    public List<Person> Persons { get; set; }
    public List<Link> Links { get; set; }
}