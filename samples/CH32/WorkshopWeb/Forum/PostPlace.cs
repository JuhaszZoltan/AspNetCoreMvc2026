namespace WorkshopWeb.Forum;

// 32.2: melyik téma hányadik oldalán van a hozzászólás?
public record PostPlace(int TopicId, string Title, int PageNumber);
