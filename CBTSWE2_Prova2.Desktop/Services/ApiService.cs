// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Serviço HTTP do Desktop WinForms para autenticação e CRUD de Usuários.
// ============================================================================

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CBTSWE2_Prova2.Domain.DTOs;

namespace CBTSWE2_Prova2.Desktop.Services;

public sealed class DesktopApiResult<T>
{
    public bool IsSuccess { get; init; }
    public bool IsUnauthorized { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }

    public static DesktopApiResult<T> Ok(T? data) => new() { IsSuccess = true, Data = data };
    public static DesktopApiResult<T> Unauthorized(string message) => new() { IsSuccess = false, IsUnauthorized = true, ErrorMessage = message };
    public static DesktopApiResult<T> Fail(string message) => new() { IsSuccess = false, ErrorMessage = message };
}

public sealed class ApiService : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public string ApiBaseUrl { get; }
    public string? Token { get; private set; }
    public int UsuarioLogadoId { get; private set; }
    public string UsuarioLogadoNome { get; private set; } = string.Empty;

    public ApiService(string apiBaseUrl)
    {
        ApiBaseUrl = apiBaseUrl;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(apiBaseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public void EncerrarSessao()
    {
        Token = null;
        UsuarioLogadoId = 0;
        UsuarioLogadoNome = string.Empty;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<DesktopApiResult<LoginResponse>> LoginAsync(string nome, string senha)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                new LoginRequest { Nome = nome.Trim(), Senha = senha },
                JsonOptions);

            if (response.IsSuccessStatusCode)
            {
                var payload = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
                if (payload is null)
                {
                    return DesktopApiResult<LoginResponse>.Fail("Resposta inválida da API ao autenticar.");
                }

                Token = payload.Token;
                UsuarioLogadoId = payload.UsuarioId;
                UsuarioLogadoNome = payload.Nome;
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", payload.Token);

                return DesktopApiResult<LoginResponse>.Ok(payload);
            }

            var msg = await LerMensagemErroAsync(response);
            return DesktopApiResult<LoginResponse>.Fail(msg);
        }
        catch (HttpRequestException)
        {
            return DesktopApiResult<LoginResponse>.Fail(
                $"Não foi possível conectar à API em {ApiBaseUrl}. Verifique se o projeto CBTSWE2_Prova2.API está em execução.");
        }
        catch (TaskCanceledException)
        {
            return DesktopApiResult<LoginResponse>.Fail("Tempo limite excedido ao comunicar com a API.");
        }
    }

    public async Task<DesktopApiResult<List<UsuarioResponse>>> ListarUsuariosAsync(string? busca = null)
    {
        var url = string.IsNullOrWhiteSpace(busca)
            ? "api/usuarios"
            : $"api/usuarios?busca={Uri.EscapeDataString(busca.Trim())}";

        return await SendAsync<List<UsuarioResponse>>(HttpMethod.Get, url, null);
    }

    public Task<DesktopApiResult<UsuarioResponse>> CriarUsuarioAsync(UsuarioCreateRequest request)
        => SendAsync<UsuarioResponse>(HttpMethod.Post, "api/usuarios", request);

    public Task<DesktopApiResult<UsuarioResponse>> AtualizarUsuarioAsync(int id, UsuarioUpdateRequest request)
        => SendAsync<UsuarioResponse>(HttpMethod.Put, $"api/usuarios/{id}", request);

    public async Task<DesktopApiResult<bool>> ExcluirUsuarioAsync(int id)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/usuarios/{id}");
            using var response = await _httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return DesktopApiResult<bool>.Unauthorized("Sessão expirada ou usuário inativado. Faça login novamente.");
            }

            if (response.IsSuccessStatusCode)
            {
                return DesktopApiResult<bool>.Ok(true);
            }

            return DesktopApiResult<bool>.Fail(await LerMensagemErroAsync(response));
        }
        catch (HttpRequestException)
        {
            return DesktopApiResult<bool>.Fail($"Falha de conexão com a API ({ApiBaseUrl}).");
        }
        catch (TaskCanceledException)
        {
            return DesktopApiResult<bool>.Fail("Tempo limite excedido ao comunicar com a API.");
        }
    }

    private async Task<DesktopApiResult<T>> SendAsync<T>(HttpMethod method, string relativeUrl, object? body)
    {
        try
        {
            using var request = new HttpRequestMessage(method, relativeUrl);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body, options: JsonOptions);
            }

            using var response = await _httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return DesktopApiResult<T>.Unauthorized("Sessão expirada ou usuário inativado. Faça login novamente.");
            }

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
                return DesktopApiResult<T>.Ok(data);
            }

            return DesktopApiResult<T>.Fail(await LerMensagemErroAsync(response));
        }
        catch (HttpRequestException)
        {
            return DesktopApiResult<T>.Fail($"Falha de conexão com a API ({ApiBaseUrl}).");
        }
        catch (TaskCanceledException)
        {
            return DesktopApiResult<T>.Fail("Tempo limite excedido ao comunicar com a API.");
        }
    }

    private static async Task<string> LerMensagemErroAsync(HttpResponseMessage response)
    {
        try
        {
            var err = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(JsonOptions);
            if (!string.IsNullOrWhiteSpace(err?.Message))
            {
                return err.Message;
            }
        }
        catch
        {
            // Usa mensagem padrão abaixo.
        }

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Usuário ou senha inválidos.",
            HttpStatusCode.Forbidden => "Usuário inativo ou sem permissão.",
            HttpStatusCode.NotFound => "Registro não encontrado.",
            HttpStatusCode.Conflict => "Conflito de dados na operação.",
            _ => $"Erro ao comunicar com a API (HTTP {(int)response.StatusCode})."
        };
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
