import Link from "next/link";
import { load, type Schemas } from "@/lib/api";

export const metadata = { title: "Fila de revisão" };

export default async function ReviewQueuePage({ searchParams }: PageProps<"/review">) {
  const params = await searchParams;
  const page = Math.max(1, Number(params.page) || 1);
  const { data } = await load<Schemas["QueuePage"]>(`/api/v1/moderation/queue?page=${page}`);

  return (
    <>
      <h1>Fila de revisão</h1>
      {params.decided && <p role="status" className="notice">Decisão registrada.</p>}
      <Link href="/review/appeals">Apelações pendentes</Link>
      {data.items.length === 0 && <p className="muted">Nada aguardando revisão.</p>}
      <ul className="stack !list-none !pl-0">
        {data.items.map((item) => (
          <li key={item.submissionId} className="card">
            <h2><Link href={`/review/${item.submissionId}`}>{item.title}</Link></h2>
            <p className="muted">Versão {item.versionNumber} · enviada em {new Date(item.submittedAt).toLocaleString("pt-BR")}</p>
          </li>
        ))}
      </ul>
      <nav aria-label="Paginação" className="flex gap-4">
        {page > 1 && <Link href={{ query: { page: page - 1 } }}>Anterior</Link>}
        {data.hasNext && <Link href={{ query: { page: page + 1 } }}>Próxima</Link>}
      </nav>
    </>
  );
}
