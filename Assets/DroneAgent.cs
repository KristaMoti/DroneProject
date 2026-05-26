using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class DroneAgent : Agent
{
    public Transform fireTransform;
    public float moveSpeed = 10f;
    private Vector3 startPosition; // Сюда сохранится твой (490, 10, 451)

    public override void Initialize()
    {
        // Запоминаем ту позицию, которую ты выставила дрону в Unity
        startPosition = transform.position;
    }

    public override void OnEpisodeBegin()
    {
        // Возвращаем дрон туда, где он стоял в начале
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;

        // Ставим огонь в радиусе 20 метров ОТ ДРОНА
        if (fireTransform != null)
        {
            float randomX = Random.Range(-20f, 20f);
            float randomZ = Random.Range(-20f, 20f);
            fireTransform.position = startPosition + new Vector3(randomX, -9f, randomZ); // -9 чтобы огонь был на земле (y=1)
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.position);
        sensor.AddObservation(fireTransform.position);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = actions.ContinuousActions[0];
        float moveY = actions.ContinuousActions[1];
        float moveZ = actions.ContinuousActions[2];

        transform.Translate(new Vector3(moveX, moveY, moveZ) * moveSpeed * Time.deltaTime);

        // ГРАНИЦЫ относительно точки старта
        float distFromStart = Vector3.Distance(transform.position, startPosition);

        // Если улетел дальше 50 метров или упал ниже земли
        if (distFromStart > 50f || transform.position.y < 0.5f)
        {
            SetReward(-1.0f);
            EndEpisode();
        }

        if (fireTransform != null)
        {
            float distanceToFire = Vector3.Distance(transform.position, fireTransform.position);
            AddReward(-0.001f);

            if (distanceToFire < 3.0f)
            {
                SetReward(2.0f);
                EndEpisode();
            }
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut) { }
}
