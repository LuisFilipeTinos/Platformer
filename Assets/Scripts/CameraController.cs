using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;

    /*
     * smoothTime: controla o quão "rápido" a câmera alcança o alvo — quanto menor, 
     * mais colada/instantânea; quanto maior, mais lenta e suave 
     * (é aproximadamente o tempo em segundos que levaria pra alcançar o destino se estivesse indo na velocidade máxima).
     */
    [SerializeField] private float smoothTime = 0.3f;

    //velocity é calculado e como é um aparâmetro 'ref' é atualizado aqui assim que o cálculo é realizado pelo SmoothDamp
    private Vector3 velocity = Vector3.zero;
    private void LateUpdate()
    {
        transform.position = Vector3.SmoothDamp(transform.position, 
            new Vector3(target.transform.position.x, target.transform.position.y, this.transform.position.z), 
            ref velocity, 
            smoothTime
        );
    }
}
