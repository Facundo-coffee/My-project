using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(
    name: "Objetivo en Rango",
    story: "distancia de [Self] a [TagObjetivo] [Operator] [Umbral]",
    category: "Conditions/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000005")]
public partial class ObjetivoEnRangoCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> TagObjetivo = new BlackboardVariable<string>(BuscadorObjetivoPorTag.TagPorDefecto);
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator = new BlackboardVariable<ConditionOperator>(ConditionOperator.LowerOrEqual);
    [SerializeReference] public BlackboardVariable<float> Umbral = new BlackboardVariable<float>(5.0f);
    [SerializeReference] public BlackboardVariable<bool> SoloDistanciaHorizontal = new BlackboardVariable<bool>(false);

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

        Vector2 posPropia = Self.Value.transform.position;
        Vector2 posObjetivo = objetivo.transform.position;
        bool soloX = SoloDistanciaHorizontal != null && SoloDistanciaHorizontal.Value;
        float distancia = soloX
            ? Mathf.Abs(posObjetivo.x - posPropia.x)
            : Vector2.Distance(posPropia, posObjetivo);

        BlackboardVariable<ConditionOperator> op = Operator ?? new BlackboardVariable<ConditionOperator>(ConditionOperator.LowerOrEqual);
        float umbral = Umbral != null ? Umbral.Value : 5.0f;
        return ConditionUtils.Evaluate(distancia, op, umbral);
    }
}
