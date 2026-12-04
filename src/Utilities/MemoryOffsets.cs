namespace KarakMenu;

// Memory offsets from the 2026-12-04 Among Us 19.1 dump (krxslaxy dumper, metadata v31).
// These are method RVAs into GameAssembly.dll, used by the Memory tab as
// reference anchors alongside the live pointer readouts.
// The dumper does not emit static-field RVAs, so these are per-class method
// anchors rather than the old static Instance pointers. Each anchor is the
// first method listed for the class in dump.cs, so re-extracting them after a
// game update means: find the class, take the first "// RVA:" line above its
// first method.
public static class MemoryOffsets
{
    public const string PlayerControlPointer = "GameAssembly.dll+676040"; // PlayerControl.get_CanMove
    public const string ShipStatusPointer = "GameAssembly.dll+6FEA80"; // ShipStatus.get_AllStepWatchers
    public const string AmongUsClientPointer = "GameAssembly.dll+5DE3F0"; // AmongUsClient.Awake
    public const string PlayerControlGetDataRva = "GameAssembly.dll+6764D0"; // PlayerControl.get_Data
}
