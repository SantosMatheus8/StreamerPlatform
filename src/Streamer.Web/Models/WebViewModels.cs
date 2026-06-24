using System.ComponentModel.DataAnnotations;

namespace Streamer.Web.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Nome completo é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirmar Senha")]
    [Compare("Password", ErrorMessage = "As senhas não coincidem")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "E-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; } = string.Empty;
}

public class SearchViewModel
{
    public string Query { get; set; } = string.Empty;
    public List<Streamer.Services.DTOs.BandDto> Bands { get; set; } = new();
    public List<Streamer.Services.DTOs.SongDto> Songs { get; set; } = new();
}

public class CreatePlaylistViewModel
{
    [Required(ErrorMessage = "O nome da playlist é obrigatório")]
    [StringLength(200)]
    [Display(Name = "Nome")]
    public string Name { get; set; } = string.Empty;
}
