namespace WorkshopWeb.Forum;

// 32.5: egy bejelentett hozzászólás, az összes indokával együtt.
public record ReportRow(int PostId, string TopicTitle, string AuthorName, string Text, List<string> Reasons);
