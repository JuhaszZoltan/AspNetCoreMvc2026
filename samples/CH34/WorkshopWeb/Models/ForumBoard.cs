using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 32.1: a fórum egy része; a témák ezek alá kerülnek.
public class ForumBoard
{
    public int Id { get; set; }

    [MaxLength(60)]
    public string Name { get; set; } = "";

    [MaxLength(200)]
    public string Description { get; set; } = "";

    public List<ForumTopic> Topics { get; set; } = [];
}
