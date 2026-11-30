using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using ICE.IPC;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace ICE.Api13;

/// <summary>
/// Compares every [EzIPC] subscriber ICE declares with the delegate the providing plugin
/// registered on that call gate, without invoking anything. See docs/TW_API13_CHANGES.md.
/// </summary>
public static class IpcProbe
{
    public enum Verdict { Ok, NotRegistered, Mismatch, Error }

    public sealed record Result(string Gate, string Expected, string Provided, Verdict Verdict);

    private static readonly Type[] Holders =
    [
        typeof(ArtisanIPC), typeof(AutoHookIPC), typeof(NavmeshIPC), typeof(LifestreamIPC),
        typeof(VislandIPC), typeof(PandoraIPC), typeof(NotificationMasterIPC),
    ];

    private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    public static List<Result> LastResults { get; private set; } = [];
    public static string? LastFile { get; private set; }

    public static void Run()
    {
        var results = new List<Result>();
        foreach (var holder in Holders)
        {
            var prefix = holder.GetField("Name", Members)?.GetRawConstantValue() as string ?? holder.Name;
            foreach (var member in holder.GetMembers(Members).Where(m => m is FieldInfo or PropertyInfo))
            {
                var attr = member.GetCustomAttribute<EzIPCAttribute>();
                var type = member is FieldInfo f ? f.FieldType : ((PropertyInfo)member).PropertyType;
                if (attr == null || !typeof(Delegate).IsAssignableFrom(type))
                    continue;

                var ipcName = (attr.IPCName ?? member.Name).Replace("%m", member.Name).Replace("%p", Svc.PluginInterface.InternalName);
                var gate = attr.ApplyPrefix ? $"{prefix}.{ipcName}" : ipcName;
                results.Add(Probe(gate, type.GetMethod("Invoke")!));
            }
        }

        LastResults = results;
        LastFile = Write(results);
    }

    /// <summary>Whether a plugin has registered an action on the call gate. Invokes nothing.</summary>
    public static bool IsRegistered(string gate)
    {
        try
        {
            var subscriber = Svc.PluginInterface.GetIpcSubscriber<object>(gate);
            var channel = subscriber.GetType().GetProperty("Channel", Members)?.GetValue(subscriber);
            return channel?.GetType().GetProperty("Action", Members)?.GetValue(channel) is Delegate;
        }
        catch
        {
            return false;
        }
    }

    private static Result Probe(string gate, MethodInfo expected)
    {
        var expectedText = Describe(expected.GetParameters().Select(p => p.ParameterType), expected.ReturnType);
        try
        {
            // Reading the channel only; GetIpcSubscriber creates an empty gate when none exists.
            var subscriber = Svc.PluginInterface.GetIpcSubscriber<object>(gate);
            var channel = subscriber.GetType().GetProperty("Channel", Members)?.GetValue(subscriber);
            var expectsFunc = expected.ReturnType != typeof(void);
            var provided = channel?.GetType().GetProperty(expectsFunc ? "Func" : "Action", Members)?.GetValue(channel) as Delegate;
            if (provided == null)
                return new(gate, expectedText, "-", Verdict.NotRegistered);

            var method = provided.Method;
            var providedParams = method.GetParameters().Select(p => p.ParameterType).ToArray();
            var providedText = Describe(providedParams, method.ReturnType);
            var expectedParams = expected.GetParameters().Select(p => p.ParameterType).ToArray();
            var match = providedParams.Length == expectedParams.Length
                && providedParams.Zip(expectedParams).All(p => p.First == p.Second)
                && (!expectsFunc || method.ReturnType == expected.ReturnType);
            return new(gate, expectedText, providedText, match ? Verdict.Ok : Verdict.Mismatch);
        }
        catch (Exception ex)
        {
            return new(gate, expectedText, ex.GetType().Name + ": " + ex.Message, Verdict.Error);
        }
    }

    private static string Describe(IEnumerable<Type> parameters, Type returns)
        => $"({string.Join(", ", parameters.Select(Name))}) -> {Name(returns)}";

    private static string Name(Type t)
        => t.IsGenericType ? $"{t.Name.Split('`')[0]}<{string.Join(", ", t.GetGenericArguments().Select(Name))}>" : t.Name;

    private static string Write(List<Result> results)
    {
        var text = new StringBuilder();
        text.AppendLine($"# ICE API13 IPC probe {DateTime.Now:yyyy-MM-dd HH:mm:ss} (nothing was invoked)");
        text.AppendLine("# verdict\tgate\tICE expects\tprovider registered");
        foreach (var r in results.OrderBy(r => r.Verdict == Verdict.Ok).ThenBy(r => r.Gate))
            text.AppendLine($"{r.Verdict}\t{r.Gate}\t{r.Expected}\t{r.Provided}");
        var path = Path.Combine(Svc.PluginInterface.ConfigDirectory.FullName, $"api13-ipc-probe-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
        File.WriteAllText(path, text.ToString(), new UTF8Encoding(true));
        Svc.Log.Information($"[ICE API13] IPC probe: {results.Count(r => r.Verdict == Verdict.Ok)} ok, " +
            $"{results.Count(r => r.Verdict == Verdict.Mismatch)} mismatch, {results.Count(r => r.Verdict == Verdict.NotRegistered)} not registered -> {path}");
        return path;
    }

    public static void Draw()
    {
        ImGui.TextWrapped("Reads each call gate's registered delegate and compares its signature with ICE's subscriber. Nothing is invoked.");
        if (ImGui.Button("Run IPC probe"))
            Run();
        if (LastFile != null)
            ImGui.TextWrapped(LastFile);

        if (LastResults.Count == 0 || !ImGui.BeginTable("api13-ipc-probe", 4, ImGuiTableFlags.Borders | ImGuiTableFlags.SizingFixedFit))
            return;
        ImGui.TableSetupColumn("Verdict");
        ImGui.TableSetupColumn("Gate");
        ImGui.TableSetupColumn("ICE expects");
        ImGui.TableSetupColumn("Provider");
        ImGui.TableHeadersRow();
        foreach (var r in LastResults.OrderBy(r => r.Verdict == Verdict.Ok).ThenBy(r => r.Gate))
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextColored(r.Verdict switch
            {
                Verdict.Ok => new Vector4(0.4f, 1f, 0.4f, 1f),
                Verdict.NotRegistered => new Vector4(0.7f, 0.7f, 0.7f, 1f),
                _ => new Vector4(1f, 0.4f, 0.4f, 1f),
            }, r.Verdict.ToString());
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(r.Gate);
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(r.Expected);
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(r.Provided);
        }
        ImGui.EndTable();
    }
}
