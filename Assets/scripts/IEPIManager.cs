/// <summary>
/// Interface implementada por cada EPIManager de cena.
/// O EPISelector usa ela sem precisar saber qual cena está ativa.
/// </summary>
public interface IEPIManager
{
    void RegistrarEscolha(string epiID);
    void ForcrarFeedback(string cenaFeedback);
}