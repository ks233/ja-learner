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
        const { type, text } = event.data

        switch (type) {
            case 'md.set':
                currentMarkdown.value = text
                break
            case 'md.append':
                currentMarkdown.value += text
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
}
</style>