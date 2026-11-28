using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiTarefas.Models;

[Table(name:"tarefas")]
public sealed class TarefaModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Codigo { get; set; }
    [Required]
    [StringLength(100)]
    public string Titulo { get; set; }  = default!;
    [Column(TypeName = "text")]
    public string Descricao { get; set; } = default!;
    public bool Conclusao { get; set; } = default!;
}
