<script lang="ts">
	interface Props {
		title: string;
		author: string | null;
		coverImageUrl: string | null;
		rating: number | null;
	}
	let { title, author, coverImageUrl, rating }: Props = $props();

	const stars = $derived(
		rating != null ? '★'.repeat(rating) + '☆'.repeat(5 - rating) : null
	);
</script>

<div class="flex flex-col overflow-hidden rounded-2xl bg-card shadow-sm">
	{#if coverImageUrl}
		<img src={coverImageUrl} alt={title} class="h-40 w-full object-cover" />
	{:else}
		<div class="flex h-40 w-full items-center justify-center bg-[#d8d2cb]">
			<svg
				xmlns="http://www.w3.org/2000/svg"
				width="48"
				height="48"
				viewBox="0 0 24 24"
				fill="none"
				stroke="#8a7a6e"
				stroke-width="1.5"
				stroke-linecap="round"
				stroke-linejoin="round"
			>
				<path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z" />
				<path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 0 3-3h7z" />
			</svg>
		</div>
	{/if}
	<div class="flex flex-col gap-1.5 p-3.5">
		<p class="line-clamp-2 font-serif text-sm font-bold text-[#1a1a1a]">{title}</p>
		{#if author}
			<p class="font-sans text-xs text-muted">{author}</p>
		{/if}
		{#if stars}
			<p class="font-sans text-sm text-accent">{stars}</p>
		{/if}
	</div>
</div>
