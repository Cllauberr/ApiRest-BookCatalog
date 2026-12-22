import Link from "next/link";
import { load, type Schemas } from "@/lib/api";

export default async function Home({ searchParams }: PageProps<"/">) {
  const params = await searchParams;
  const q = typeof params.q === "string" ? params.q.slice(0, 100) : "";
  const page = Math.max(1, Number(params.page) || 1);
  const query = new URLSearchParams({ page: String(page), ...(q && { q }) });
  const { data } = await load<Schemas["ResourcePage"]>(`/api/v1/resources?${query}`, { anonymous: true });

  return (
    <>
      <h1>Biblioteca de casos de teste</h1>
      {params.forbidden && <p role="alert" className="alert">Você não tem acesso a essa página.</p>}
      {params.removed && <p role="status" className="notice">Recurso retirado de circulação.</p>}
      <form role="search" className="row">
        <label>
          Pesquisar
          <input type="search" name="q" defaultValue={q} maxLength={100} />
        </label>
        <button type="submit" className="button">Buscar</button>
      </form>
      {data.items.length === 0 ? (
        <p className="muted">Nenhum caso publicado encontrado.</p>
      ) : (
        <ul className="stack !list-none !pl-0">
          {data.items.map((item) => (
            <li key={item.resourceId} className="card">
              <h2><Link href={`/resources/${item.resourceId}`}>{item.version.title}</Link></h2>
              <p className="muted">{item.category.name} · {item.version.language}</p>
              {item.version.summary && <p>{item.version.summary}</p>}
            </li>
          ))}
        </ul>
      )}
      <nav aria-label="Paginação" className="flex gap-4">
        {page > 1 && <Link href={{ query: { q, page: page - 1 } }}>Anterior</Link>}
        {data.hasNext && <Link href={{ query: { q, page: page + 1 } }}>Próxima</Link>}
      </nav>
    </>
  );
}
