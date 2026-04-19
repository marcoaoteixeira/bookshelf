export interface BookItem {
	id: string;
	userId: string;
	title: string;
	author: string | null;
	coverImageUrl: string | null;
	rating: number | null;
}

export interface BooksPage {
	items: BookItem[];
	total: number;
	start: number;
	limit: number;
}

export interface GetBooksParams {
	userId: string;
	name?: string;
	start?: number;
	limit?: number;
}

export async function getBooksAsync(baseUrl: string, params: GetBooksParams): Promise<BooksPage> {
	const url = new URL('/api/books', baseUrl);
	url.searchParams.set('userId', params.userId);
	if (params.name) url.searchParams.set('name', params.name);
	if (params.start !== undefined) url.searchParams.set('start', String(params.start));
	if (params.limit !== undefined) url.searchParams.set('limit', String(params.limit));

	const response = await fetch(url.toString());
	if (!response.ok) {
		throw new Error(`GET /api/books failed with status ${response.status}`);
	}
	return response.json() as Promise<BooksPage>;
}
