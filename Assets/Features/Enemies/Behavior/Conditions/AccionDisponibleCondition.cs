using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(
    name: "Acción Disponible (Cooldown)",
    story: "[Self] tiene disponible la acción [ClaveAccion]",
    category: "Conditions/Enemies",
    id: "a1e4c9107b2f4d8e9a11000000000007")]
public partial class AccionDisponibleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<string> ClaveAccion = new BlackboardVariable<string>("Disparo");

    public override bool IsTrue()
    {
        if (Self == null || Self.Value == null)
        {
            return false;
        }

        ControladorEnemigo2D controlador = Self.Value.GetComponent<ControladorEnemigo2D>();
        if (controlador == null)
        {
            return true;
        }

        if (!controlador.EstaActivo)
        {
            return false;
        }

        string clave = ClaveAccion != null ? ClaveAccion.Value : string.Empty;
        return !controlador.EstaEnCooldown(clave);
    }
}
