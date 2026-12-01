<script lang="ts">
  import { getApiRecords, getApiRecordsRandom } from '$lib/api/sdk.gen';
  import type { RecordDto } from '$lib/api/types.gen';

  let records = $state<RecordDto[]>([]);
  let randomChoice = $state<RecordDto | null>(null);

  async function fetchShelf() {
      const response = await getApiRecords();
      records = response.data ?? [];
  }

  async function spinRandom() {
    const response = await getApiRecordsRandom();
    randomChoice = response.data ?? null;
  }

  $effect(() => {
    fetchShelf();
  });
</script>

<div class="max-w-4xl mx-auto p-8">
  <h1 class="text-4xl">Vinyl Shelf</h1>

    <button 
      onclick={spinRandom} 
      class="bg-blue-600 hover:bg-blue-700 text-white rounded-full p-4 m-3"
    >
      Surprise Me
    </button>

    {#if randomChoice}
        <p>Random Choice:</p>
        <h3>{randomChoice.title}</h3>
    {/if}

    <div class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6">
      {#each records as record (record.id)}

          <strong>{record.title}</strong>
          <p>{record.artist} • {record.releaseYear}</p>
          
          <span>
            {record.genreName}
          </span>
      {/each}
    </div>
</div>