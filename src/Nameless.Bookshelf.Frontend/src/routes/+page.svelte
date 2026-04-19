<script lang="ts">
	import { goto } from '$app/navigation';
	import BookCard from '$lib/components/BookCard.svelte';
	import StatCard from '$lib/components/StatCard.svelte';
	import type { PageData } from './$types';

	let { data }: { data: PageData } = $props();

	let searchValue = $state('');

	$effect(() => {
		searchValue = data.name ?? '';
	});

	const hasPrev = $derived(data.start > 0);
	const hasNext = $derived(data.start + data.limit < data.total);
	const rangeStart = $derived(data.total === 0 ? 0 : data.start + 1);
	const rangeEnd = $derived(Math.min(data.start + data.limit, data.total));

	function buildUrl(start: number) {
		const params = new URLSearchParams();
		if (data.name) params.set('name', data.name);
		params.set('start', String(start));
		return '/?' + params.toString();
	}

	function handleSearch(e: Event) {
		e.preventDefault();
		const params = new URLSearchParams();
		if (searchValue.trim()) params.set('name', searchValue.trim());
		params.set('start', '0');
		goto('/?' + params.toString());
	}

	function prevPage() {
		goto(buildUrl(Math.max(0, data.start - data.limit)));
	}

	function nextPage() {
		goto(buildUrl(data.start + data.limit));
	}
</script>

<div class="flex flex-col gap-7 p-8">
	<!-- API error banner -->
	{#if data.apiError}
		<div class="rounded-xl bg-red-50 px-4 py-3 font-sans text-sm text-red-700">
			Could not reach the books API. Showing cached or empty results.
		</div>
	{/if}

	<!-- Top bar -->
	<div class="flex items-center gap-4">
		<div class="flex flex-1 flex-col gap-0.5">
			<h1 class="font-serif text-[28px] font-bold text-[#1a1a1a]">My Library</h1>
			<p class="font-sans text-sm text-muted">
				{data.total} book{data.total === 1 ? '' : 's'} in your collection
			</p>
		</div>
		<div class="flex items-center gap-3">
			<form onsubmit={handleSearch}>
				<div class="flex h-[38px] w-[220px] items-center gap-2 rounded-full bg-[#e8e0d8] px-4">
					<svg
						xmlns="http://www.w3.org/2000/svg"
						width="16"
						height="16"
						viewBox="0 0 24 24"
						fill="none"
						stroke="#6b6b6b"
						stroke-width="2"
						stroke-linecap="round"
						stroke-linejoin="round"
					>
						<circle cx="11" cy="11" r="8" />
						<path d="m21 21-4.3-4.3" />
					</svg>
					<input
						type="text"
						placeholder="Search books..."
						bind:value={searchValue}
						class="flex-1 bg-transparent font-sans text-sm text-[#1a1a1a] placeholder:text-[#9b9b9b] focus:outline-none"
					/>
				</div>
			</form>
			<button
				class="flex h-[38px] items-center gap-2 rounded-full bg-accent px-5 font-sans text-sm font-semibold text-white"
			>
				<svg
					xmlns="http://www.w3.org/2000/svg"
					width="16"
					height="16"
					viewBox="0 0 24 24"
					fill="none"
					stroke="currentColor"
					stroke-width="2"
					stroke-linecap="round"
					stroke-linejoin="round"
				>
					<path d="M5 12h14" />
					<path d="M12 5v14" />
				</svg>
				Add Book
			</button>
		</div>
	</div>

	<!-- Stats row -->
	<div class="grid grid-cols-3 gap-4">
		<StatCard value={data.total} label="Total Books" />
		<StatCard value={0} label="Currently Reading" accent />
		<StatCard value={0} label="Books Lent" />
	</div>

	<!-- Section header -->
	<h2 class="font-serif text-xl font-bold text-[#1a1a1a]">All Books</h2>

	<!-- Book grid -->
	{#if data.items.length > 0}
		<div class="grid grid-cols-2 gap-5 sm:grid-cols-3 lg:grid-cols-4">
			{#each data.items as book (book.id)}
				<BookCard
					title={book.title}
					author={book.author}
					coverImageUrl={book.coverImageUrl}
					rating={book.rating}
				/>
			{/each}
		</div>
	{:else}
		<div class="flex flex-col items-center gap-2 py-16 text-center">
			<p class="font-serif text-lg font-bold text-[#1a1a1a]">
				{data.name ? 'No books match your search.' : 'Your library is empty.'}
			</p>
			<p class="font-sans text-sm text-muted">
				{data.name ? 'Try a different title.' : 'Add your first book to get started.'}
			</p>
		</div>
	{/if}

	<!-- Pagination -->
	{#if data.total > data.limit}
		<div class="flex items-center justify-between pt-2">
			<span class="font-sans text-sm text-muted">
				Showing {rangeStart}–{rangeEnd} of {data.total}
			</span>
			<div class="flex gap-2">
				<button
					onclick={prevPage}
					disabled={!hasPrev}
					class="rounded-full border border-[#d8d2cb] px-4 py-1.5 font-sans text-sm text-[#1a1a1a] disabled:opacity-40"
				>
					Previous
				</button>
				<button
					onclick={nextPage}
					disabled={!hasNext}
					class="rounded-full border border-[#d8d2cb] px-4 py-1.5 font-sans text-sm text-[#1a1a1a] disabled:opacity-40"
				>
					Next
				</button>
			</div>
		</div>
	{/if}
</div>
