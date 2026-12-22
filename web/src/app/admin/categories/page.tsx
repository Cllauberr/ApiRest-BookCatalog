import { ActionForm } from "@/components/action-form";
import { saveCategory } from "@/lib/actions";
import { load, type Schemas } from "@/lib/api";

export const metadata = { title: "Categorias" };

type Category = Schemas["CategoryAdminResponse"];

export default async function CategoriesPage() {
  const { data } = await load<{ items: Category[] }>(
    "/api/v1/taxonomies/test-case-library/categories?includeUnpublished=true&pageSize=100",
  );

  return (
    <>
      <h1>Categorias</h1>
      <section className="card">
        <h2>Nova categoria</h2>
        <CategoryForm categories={data.items} />
      </section>
      {data.items.map((category) => (
        <section key={category.categoryId} className="card">
          <h2>{category.name}</h2>
          <CategoryForm category={category} categories={data.items} />
        </section>
      ))}
    </>
  );
}

function CategoryForm({ category, categories }: { category?: Category; categories: Category[] }) {
  return (
    <ActionForm action={saveCategory} submit={category ? "Salvar" : "Criar categoria"}>
      <input type="hidden" name="categoryId" value={category?.categoryId ?? ""} />
      <div className="row">
        <label>
          Nome
          <input name="name" required maxLength={100} defaultValue={category?.name} />
        </label>
        <label>
          Slug
          <input name="slug" required maxLength={100} pattern="[a-z0-9]+(-[a-z0-9]+)*" defaultValue={category?.slug} />
        </label>
        <label>
          Categoria-pai
          <select name="parentCategoryId" defaultValue={category?.parentCategoryId ?? ""}>
            <option value="">Nenhuma</option>
            {categories
              .filter((item) => item.categoryId !== category?.categoryId)
              .map((item) => <option key={item.categoryId} value={item.categoryId}>{item.name}</option>)}
          </select>
        </label>
      </div>
      <label className="check">
        <input type="checkbox" name="isPublishable" defaultChecked={category?.isPublishable ?? true} />
        Publicável
      </label>
    </ActionForm>
  );
}
