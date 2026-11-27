// API 13 build of NotificationMasterAPI (see api13/Api13.BeforeSdk.targets).
using Dalamud.Plugin.Ipc;

namespace NotificationMasterAPI;

internal static class Api13CallGateCompat
{
    // API 13 defines HasFunction for the other arities but not for five arguments plus a
    // return value. Reporting true lets the caller invoke the function; its existing
    // catch (IpcNotReadyError) handles a provider that is not registered.
    extension<T1, T2, T3, T4, T5, TRet>(ICallGateSubscriber<T1, T2, T3, T4, T5, TRet> subscriber)
    {
        public bool HasFunction => true;
    }
}
