namespace WorkshopWeb.Chat;

// 33.2: egy üzenet, ahogy az egyik fél látja. A szövegen és az időn kívül
// csak az derül ki belőle, hogy a sajátja-e; a másik fél azonosítója nem.
public record MessageRow(int Id, bool IsMine, string Text, string Time, Guid ClientId);
