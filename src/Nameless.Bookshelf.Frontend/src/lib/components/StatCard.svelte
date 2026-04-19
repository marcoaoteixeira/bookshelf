<script lang="ts">
	interface Props {
		value: number | string;
		label: string;
		accent?: boolean;
	}
	let { value, label, accent = false }: Props = $props();
</script>

<div class="flex flex-col gap-1 rounded-2xl bg-card p-5 shadow-sm">
	<span class="font-sans text-[28px] font-bold {accent ? 'text-accent' : 'text-[#1a1a1a]'}">{value}</span>
	<span class="font-sans text-xs text-muted">{label}</span>
</div>
