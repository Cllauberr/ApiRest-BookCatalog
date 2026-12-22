import Link from "next/link";
import { ActionForm } from "@/components/action-form";
import { appeal } from "@/lib/actions";
import { load, type Schemas } from "@/lib/api";

export const metadata = { title: "Minhas contribuições" };

export default async function AuthorPage({ searchParams }: PageProps<"/author">) {
  const page = Math.max(1, Number((await searchParams).page) || 1);
  const { data } = await load<Schemas["ContributionPage"]>(`/api/v1/me/contributions?page=${page}`);

  return (
    <>
      <h1>Minhas contribuições</h1>
      <Link href="/author/new" className="button">Novo caso de teste</Link>
      {data.items.length === 0 && <p className="muted">Você ainda não criou casos.</p>}
      <ul className="stack !list-none !pl-0">
        {data.items.map((item) => {
          const rejected = item.versionStatus === "Rejected" && item.submissionId;
          const archived = item.availability === "Archived" && item.versionStatus === "Published";
          return (
            <li key={`${item.resourceId}-${item.versionNumber}`} className="card stack">
              <div>
                <h2><Link href={`/author/${item.resourceId}/${item.versionNumber}`}>{item.title}</Link></h2>
                <p className="muted">
                  Versão {item.versionNumber} · {item.versionStatus} · {item.availability}
                  {item.appealStatus && ` · apelação: ${item.appealStatus}`}
                </p>
              </div>
              {(rejected || archived) && !item.appealStatus && (
                <ActionForm action={appeal} submit="Apelar" variant="button secondary">
                  {rejected && <input type="hidden" name="submissionId" value={item.submissionId!} />}
                  <input type="hidden" name="resourceId" value={item.resourceId} />
                  <label>
                    Justificativa da apelação
                    <textarea name="justification" required maxLength={2000} />
                  </label>
                </ActionForm>
              )}
            </li>
          );
        })}
      </ul>
      <nav aria-label="Paginação" className="flex gap-4">
        {page > 1 && <Link href={{ query: { page: page - 1 } }}>Anterior</Link>}
        {data.hasNext && <Link href={{ query: { page: page + 1 } }}>Próxima</Link>}
      </nav>
    </>
  );
}
