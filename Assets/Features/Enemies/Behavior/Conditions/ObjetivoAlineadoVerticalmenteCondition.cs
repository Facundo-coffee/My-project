using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(
    name: "Objetivo Alineado Verticalmente",
    story: "[Self] alineado en Y con [TagObjetivo] dentro de [ToleranciaVertical]",
    category: "Conditions/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000006")]
public partial class ObjetivoAlineadoVerticalmenteCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [SerializeReference] public BlackboardVariable<float> ToleranciaVertical = new BlackboardVariable<float>(0.4f);

    public override bool IsTrue()
    {
        if (Self == null || Self.Value == null)
        {
            return false;
        }

        string tag = TagObjetivo != null ? TagObjetivo.Value : BuscadorObjetivoPorTag.TagPorDefecto;
        GameObject objetivo = BuscadorObjetivoPorTag.BuscarPorTag(tag);
        if (objetivo == null)
        {
            return false;
        }

        float tolerancia = ToleranciaVertical != null ? Mathf.Max(0.01f, ToleranciaVertical.Value) : 0.4f;
        float diferenciaY = Mathf.Abs(objetivo.transform.position.y - Self.Value.transform.position.y);
        return diferenciaY <= tolerancia;
    }
}
