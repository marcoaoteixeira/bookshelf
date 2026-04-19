<nav class="flex h-full w-60 shrink-0 flex-col gap-6 bg-sidebar px-5 py-6">
	<!-- Brand -->
	<div class="flex items-center gap-2.5">
		<svg
			xmlns="http://www.w3.org/2000/svg"
			width="24"
			height="24"
			viewBox="0 0 24 24"
			fill="none"
			stroke="#d4916e"
			stroke-width="2"
			stroke-linecap="round"
			stroke-linejoin="round"
		>
			<path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z" />
			<path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 0 3-3h7z" />
		</svg>
		<span class="font-serif text-lg font-bold text-white">Bookshelf</span>
	</div>

	<!-- Nav -->
	<div class="flex flex-col gap-1">
		<a
			href="/"
			class="flex h-10 items-center gap-2.5 rounded-lg bg-accent px-3 font-sans text-sm font-semibold text-white"
		>
			<svg
				xmlns="http://www.w3.org/2000/svg"
				width="18"
				height="18"
				viewBox="0 0 24 24"
				fill="none"
				stroke="currentColor"
				stroke-width="2"
				stroke-linecap="round"
				stroke-linejoin="round"
			>
				<rect width="8" height="18" x="3" y="3" rx="1" />
				<path d="M7 3v18" />
				<path
					d="M20.4 18.9c.2.5-.1 1.1-.6 1.3l-1.9.7c-.5.2-1.1-.1-1.3-.6L11 5.1c-.2-.5.1-1.1.6-1.3l1.9-.7c.5-.2 1.1.1 1.3.6Z"
				/>
			</svg>
			My Library
		</a>

		<a
			href="#lent"
			class="flex h-10 items-center gap-2.5 rounded-lg px-3 font-sans text-sm text-muted hover:bg-white/5"
		>
			<svg
				xmlns="http://www.w3.org/2000/svg"
				width="18"
				height="18"
				viewBox="0 0 24 24"
				fill="none"
				stroke="currentColor"
				stroke-width="2"
				stroke-linecap="round"
				stroke-linejoin="round"
			>
				<circle cx="18" cy="5" r="3" />
				<circle cx="6" cy="12" r="3" />
				<circle cx="18" cy="19" r="3" />
				<line x1="8.59" x2="15.42" y1="13.51" y2="17.49" />
				<line x1="15.41" x2="8.59" y1="6.51" y2="10.49" />
			</svg>
			Lent Books
		</a>

		<a
			href="#wishlist"
			class="flex h-10 items-center gap-2.5 rounded-lg px-3 font-sans text-sm text-muted hover:bg-white/5"
		>
			<svg
				xmlns="http://www.w3.org/2000/svg"
				width="18"
				height="18"
				viewBox="0 0 24 24"
				fill="none"
				stroke="currentColor"
				stroke-width="2"
				stroke-linecap="round"
				stroke-linejoin="round"
			>
				<polygon
					points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"
				/>
			</svg>
			Wishlist
		</a>

		<a
			href="#settings"
			class="flex h-10 items-center gap-2.5 rounded-lg px-3 font-sans text-sm text-muted hover:bg-white/5"
		>
			<svg
				xmlns="http://www.w3.org/2000/svg"
				width="18"
				height="18"
				viewBox="0 0 24 24"
				fill="none"
				stroke="currentColor"
				stroke-width="2"
				stroke-linecap="round"
				stroke-linejoin="round"
			>
				<path
					d="M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z"
				/>
				<circle cx="12" cy="12" r="3" />
			</svg>
			Settings
		</a>
	</div>

	<div class="flex-1"></div>

	<!-- User footer -->
	<div class="flex items-center gap-2.5">
		<div
			class="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-accent font-sans text-sm font-bold text-white"
		>
			M
		</div>
		<span class="font-sans text-sm font-medium text-white">Marco Teixeira</span>
	</div>
</nav>
