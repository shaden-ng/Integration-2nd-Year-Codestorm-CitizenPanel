import {dirname, resolve} from 'path';
import {defineConfig} from 'vite';
import {fileURLToPath} from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = dirname(__filename);

export default defineConfig({
    base: './', build: {
        sourcemap: true,
        outDir: resolve(__dirname, '..', 'wwwroot', 'dist'),
        emptyOutDir: true,
        rollupOptions: {
            input: {
                index: resolve(__dirname, 'src/ts/index.ts'),
                site: resolve(__dirname, 'src/ts/site.ts'),
                validation: resolve(__dirname, 'src/ts/validation.ts'),
                invitation: resolve(__dirname, 'src/ts/invitation.ts'),
                participate: resolve(__dirname, 'src/ts/participate.ts'),
                thankYou: resolve(__dirname, 'src/ts/thankYou.ts'),
                recommendation: resolve(__dirname, 'src/ts/recommendation.ts'),
                votes: resolve(__dirname, 'src/ts/votes.ts'),
                submitAnswers: resolve(__dirname, 'src/ts/submitAnswers.ts'),
                criteria: resolve(__dirname, 'src/ts/criteria.ts'),
                countdown: resolve(__dirname, 'src/ts/countdown.ts'),
                resultChart: resolve(__dirname, 'src/ts/resultChart.ts'),
                question: resolve(__dirname, 'src/ts/quiz/question.ts'),
                acceptedByUser: resolve(__dirname, 'src/ts/participate/acceptedByUser.ts'),
                ambitionLevel: resolve(__dirname, 'src/ts/ambitionLevel/ambitionLevel.ts'),
                home: resolve(__dirname, 'src/ts/home/previewImage.ts'),
                timeline: resolve(__dirname, 'src/ts/timeline/timeline.ts'),
                myPanel: resolve(__dirname, 'src/ts/myPanel/myPanel.ts'),
                summary: resolve(__dirname, 'src/ts/panelpage/summary.ts'),
                upload: resolve(__dirname,'src/ts/panelpage/upload.ts'),
                startCountdown: resolve(__dirname, 'src/ts/startCountdown.ts'),
                addPanelPageContent: resolve(__dirname, 'src/ts/panelpage/addPanelPageContent.ts'),
                editPanelPageContent: resolve(__dirname, 'src/ts/panelpage/editPanelPageContent.ts'),
                progressChart: resolve(__dirname, 'src/ts/progressChart.ts'),
                adminPolicyResourceRule: resolve(__dirname, 'src/ts/adminPolicyResourceRule/policyResourceRule.ts'),
                panelmember: resolve(__dirname,'src/ts/panelmembers/drawPanelmembers.ts'),
                participantStatus: resolve(__dirname,'src/ts/panelmembers/participantStatusChart.ts')
            },
            output: {
                entryFileNames: '[name].entry.js',
                assetFileNames: (assetInfo) => {
                    if (assetInfo.name.endsWith('.css')) {
                        return '[name].css';
                    }
                    return '[name].[ext]';
                }
            }
        }
    },
    resolve: {
        extensions: ['.ts', '.js']
    },
    css: {
        preprocessorOptions: {
            scss: {
                // scss options if needed
            }
        }
    },
});
