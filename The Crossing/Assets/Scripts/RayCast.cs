using UnityEngine;

public class RaycastSuelo : MonoBehaviour
{
    [SerializeField] private float distanciaMaxima = 200f;
    [SerializeField] private LayerMask capaSuelo = ~0;

    private Camera camara;

    public bool HayPunto { get; private set; }
    public Vector3 Punto { get; private set; }

    private void Start()
    {
        camara = Camera.main;
    }

    private void Update()
    {
        Ray rayo = camara.ScreenPointToRay(Input.mousePosition);

        HayPunto = Physics.Raycast(rayo, out RaycastHit hit, distanciaMaxima, capaSuelo);

        if (HayPunto)
        {
            Punto = hit.point;
        }
    }
}