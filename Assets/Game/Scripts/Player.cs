using UnityEngine;
using Mirror;

public enum Vitals : byte
{ 
    Stamina,
    Hunger,
    Thirst,
    Temperature,
    Blood
}

public struct Vital
{
    public int id;
    public string name;
    public string description;
    public float value;
    public float maxValue;
    public float regenRate;
}

public enum Ailments : byte
{ 
    Hypothermia,
    Bleeding,
    FoodPoisoning,
    Infection,
    Poisoning,
    Flu,
    RadiationSickness
}

public struct Ailment
{
    public string name;
    public int stage;
    public double timeApplied;
}

public class Player : NetworkBehaviour
{
    public readonly SyncList<Vital> vitals = new SyncList<Vital>();
    public readonly SyncList<Ailment> ailments = new SyncList<Ailment>();

    public override void OnStartServer()
    {
        base.OnStartServer();
        CreateBaseVitals();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        vitals.Callback += OnVitalsChanged;


        for (int i = 0; i < vitals.Count; i++)
        {
            OnVitalsChanged(SyncList<Vital>.Operation.OP_ADD, i, default, vitals[i]);
        }
    }

    private void OnVitalsChanged(SyncList<Vital>.Operation op, int index, Vital oldItem, Vital newItem)
    {
        switch (op)
        {
            case SyncList<Vital>.Operation.OP_ADD:
                Debug.Log($"New vital added: {newItem.name} at index {index}");

                break;

            case SyncList<Vital>.Operation.OP_SET:
                Debug.Log($"Vital updated: {oldItem.name} at index {index} now has value {newItem.value}");
                break;

            case SyncList<Vital>.Operation.OP_REMOVEAT:
                Debug.Log($"Vital removed at index {index}");
                break;

            case SyncList<Vital>.Operation.OP_CLEAR:
                Debug.Log("All vitals cleared.");
                break;

            case SyncList<Vital>.Operation.OP_INSERT:
                Debug.Log($"New vital inserted: {newItem.name} at index {index}");
                break;
        }
    }

    private void OnAilmentsChanged(SyncList<Ailment>.Operation op, int index, Ailment oldItem, Ailment newItem)
    {
        switch (op)
        {
            case SyncList<Ailment>.Operation.OP_ADD:
                Debug.Log($"New vital added: {newItem.name} at index {index}");
                break;

            case SyncList<Ailment>.Operation.OP_SET:
                Debug.Log($"Vital updated: {oldItem.name} at index {index} progressed to stage {newItem.stage}");
                break;

            case SyncList<Ailment>.Operation.OP_REMOVEAT:
                Debug.Log($"Vital removed at index {index}");
                break;

            case SyncList<Ailment>.Operation.OP_CLEAR:
                Debug.Log("All vitals cleared.");
                break;

            case SyncList<Ailment>.Operation.OP_INSERT:
                Debug.Log($"New vital inserted: {newItem.name} at index {index}");
                break;
        }
    }

    [Server]
    private void CreateBaseVitals()
    {
        vitals.Add(new Vital { id = (int)Vitals.Stamina, name = "Stamina", description = "How long can you run?", value = 100f, maxValue = 100f, regenRate = 0.2f });
        vitals.Add(new Vital { id = (int)Vitals.Hunger, name = "Hunger", description = "How long can you last without food?", value = 600f, maxValue = 5000f, regenRate = 0.2f });
        vitals.Add(new Vital { id = (int)Vitals.Thirst, name = "Thirst", description = "How long can you last without water?", value = 500f, maxValue = 5000f, regenRate = 0.2f });
        vitals.Add(new Vital { id = (int)Vitals.Temperature, name = "Temperature", description = "How hot or cold are you?", value = 100f, maxValue = 100f, regenRate = 0.2f });
        vitals.Add(new Vital { id = (int)Vitals.Blood, name = "Blood", description = "I'd like to keep it all.", value = 5000f, maxValue = 5000f, regenRate = 0.2f });
    }

    [Server]
    public void ServerTakeBlood(float amount)
    {
        Vital blood = vitals[(int)Vitals.Blood];
        blood.value -= amount;
        vitals[(int)Vitals.Blood] = blood;
    }
}