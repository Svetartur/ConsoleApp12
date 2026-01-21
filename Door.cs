namespace ConsoleApp12
{
    class Door
    {
        public delegate void DoorDelegate();
        public DoorDelegate doorDelegate;
        public event DoorDelegate? OnDoorOpen;

        public bool IsOpen { get; set; }
        public void OpenDoor()
        {
            IsOpen = true;
            OnDoorOpen?.Invoke();
        }
    }
}
