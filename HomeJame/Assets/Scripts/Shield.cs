using System.Collections;
using UnityEngine;

public class Shield : MonoBehaviour
{
    [SerializeField] private GameObject _blockShield;
    [SerializeField] private LayerMask _whatCanToBlock;
    [SerializeField] private AudioSource _onBlockSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            if (((1 << collision.gameObject.layer) & _whatCanToBlock) != 0f)
            {
                StartCoroutine(Block());
            }
        }
    }

    private IEnumerator Block()
    {
        _blockShield.SetActive(true);
        _onBlockSound.Play();

        yield return new WaitForSeconds(0.3f);
        _blockShield.SetActive(false);
    }
}
