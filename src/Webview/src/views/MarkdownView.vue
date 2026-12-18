<template>
    <div id="md-container">
        <article class="markdown-body" v-html="curentHTML">
        </article>

    </div>
</template>


<script setup>
import { computed, onMounted, ref } from 'vue';
import { marked } from 'marked';

const currentMarkdown = ref('')
const curentHTML = computed(() => marked.parse(currentMarkdown.value))

onMounted(() => {
    curentHTML.value = marked.parse('# Marked in the browser\n\nRendered by **marked**.');
    window.chrome.webview.addEventListener('message', event => {
        const { type, payload } = event.data

        switch (type) {
            case 'md.set':
                currentMarkdown.value = payload
                break
            case 'md.append':
                currentMarkdown.value += payload
                break
        }
    })
})
</script>

<style>
@import '../github-markdown.css';
</style>

<style scoped>
#md-container {
    flex: 1;
    text-align: left;
    padding: 4px;
    overflow: auto;
    min-width: 0;
}

::-webkit-scrollbar {
  width: 12px;
  height: 12px;
}

::-webkit-scrollbar-track {
  background: transparent;
}

::-webkit-scrollbar-thumb {
  background-color: #c1c1c1;
  border: 3px solid transparent;
  border-radius: 999px;
  background-clip: content-box;
}

::-webkit-scrollbar-thumb:hover {
  background-color: #909090;
}
</style>