import { getBooksAsync } from '$lib/api/books';
import { DEFAULT_LIMIT, DEMO_USER_ID } from '$lib/constants';

export const load = async ({ url }) => {
	const apiBase = process.env['services__api__http__0'] ?? 'http://localhost:5000';
	const name = url.searchParams.get('name') ?? undefined;
	const start = Math.max(0, Number(url.searchParams.get('start') ?? 0));

	try {
		const data = await getBooksAsync(apiBase, { userId: DEMO_USER_ID, name, start, limit: DEFAULT_LIMIT });
		return { ...data, name: name ?? null, apiError: false };
	} catch (error) {
		console.error('[books] Failed to load books from API:', error);
		return { items: [], total: 0, start, limit: DEFAULT_LIMIT, name: name ?? null, apiError: true };
	}
};
