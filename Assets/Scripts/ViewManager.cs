using UnityEngine;

public class ViewManager : MonoBehaviour
{
    public static ViewManager Instance {  get; private set; }
    [SerializeField] private bool autoInitialize;
    [SerializeField] private View[] views;
    [SerializeField] private View defualtView;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        if (autoInitialize)
        {
            Initialize();
        }
    }
    public void Initialize()
    {
        foreach (View view in views) 
        {
            view.Initialize();
            view.Hide();
        }
        if (defualtView != null)
        {
            defualtView.Show();
        }
    }
    public void Show<TView>(object args = null) where TView : View
    {
        foreach (View view in views)
        {
            if (view is TView)
            {
                view.Show(args);
            }
            else
            {
                view.Hide();
            }
        }
    }
}
