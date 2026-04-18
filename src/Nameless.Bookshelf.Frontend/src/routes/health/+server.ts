// src/routes/health/+server.ts
import { json } from '@sveltejs/kit';

export function GET() {
    // Add database check or other service health checks here
    return json({ status: 'ok' }, { status: 200 });
}