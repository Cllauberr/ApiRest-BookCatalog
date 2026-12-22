import { ActionForm } from "@/components/action-form";
import { decideAppeal } from "@/lib/actions";
import { load, type Schemas } from "@/lib/api";

export const metadata = { title: "Apelações" };

export default async function AppealsPage() {
  const { data } = await load<Schemas["AppealPage"]>("/api/v1/moderation/appeals?pageSize=100");

  return (
    <>
      <h1>Apelações pendentes</h1>
      {data.items.length === 0 && <p className="muted">Nenhuma apelação pendente.</p>}
      <ul className="stack !list-none !pl-0">
        {data.items.map((item) => (
          <li key={item.appealId} className="card stack">
            <h2>{item.target === "Rejection" ? "Rejeição contestada" : "Arquivamento contestado"}</h2>
            <p>{item.justification}</p>
            <ActionForm action={decideAppeal} submit="Registrar decisão">
              <input type="hidden" name="appealId" value={item.appealId} />
              <label>
                Decisão
                <select name="decision">
                  <option value="Denied">Negar</option>
                  <option value="Accepted">Aceitar</option>
                </select>
              </label>
              <label>
                Motivo
                <textarea name="reason" required maxLength={2000} />
              </label>
            </ActionForm>
          </li>
        ))}
      </ul>
    </>
  );
}
