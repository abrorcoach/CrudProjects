namespace CqrsMusicAlbum.Application.Dtos;

public class MusicAlbumDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Genre { get; set; }
    public string Label { get; set; }
    public double Price { get; set; }
    public int TracksCount { get; set; }
    public string Duration { get; set; }
    public string Format { get; set; }
    public string Language { get; set; }
}
