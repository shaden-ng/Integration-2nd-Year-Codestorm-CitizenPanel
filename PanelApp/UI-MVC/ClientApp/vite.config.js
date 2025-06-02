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
                invitation: resolve(__dirname, 'src/ts/panelInvitation/invitation/invitation.ts'),
                recommendation: resolve(__dirname, 'src/ts/recommendation/recommendationAndTimer/recommendation.ts'),
                votes: resolve(__dirname, 'src/ts/voting/voting/votes.ts'),
                submitAnswers: resolve(__dirname, 'src/ts/submitAnswer/answer/submitAnswers.ts'),
                criteria: resolve(__dirname, 'src/ts/panelCriteria/criteria/criteria.ts'),
                countdown: resolve(__dirname, 'src/ts/recommendation/recommendationAndTimer/secondCountdown.ts'),
                resultChart: resolve(__dirname, 'src/ts/recommendationChart/chart/resultChart.ts'),
                question: resolve(__dirname, 'src/ts/quiz/question/question.ts'),
                acceptedByUser: resolve(__dirname, 'src/ts/participate/acceptedByUser/acceptedByUser.ts'),
                ambitionLevel: resolve(__dirname, 'src/ts/ambitionLevel/ambition/ambitionLevel.ts'),
                home: resolve(__dirname, 'src/ts/home/previewImage.ts'),
                timeline: resolve(__dirname, 'src/ts/timeline/timelineWithSteps/timelineWithSteps.ts'),
                myPanel: resolve(__dirname, 'src/ts/myPanel/panel/myPanel.ts'),
                uploadAndSummary: resolve(__dirname, 'src/ts/meeting/uploadAndSummary.ts'),
                startCountdown: resolve(__dirname, 'src/ts/recommendation/recommendationAndTimer/firstCountdown.ts'),
                addPanelPageContent: resolve(__dirname, 'src/ts/panelpage/panelPageContents/addPanelPageContent.ts'),
                editPanelPageContent: resolve(__dirname, 'src/ts/panelpage/panelPageContents/editPanelPageContent.ts'),
                progressChart: resolve(__dirname, 'src/ts/recommendationChart/chart/progressChart.ts'),
                adminPolicyResourceRule: resolve(__dirname, 'src/ts/adminPolicyResourceRule/policyResourceRule/policyResourceRule.ts'),
                panelmember: resolve(__dirname,'src/ts/panelmembers/drawPanelmembers.ts'),
                participantStatus: resolve(__dirname,'src/ts/panelmembers/participantStatusChart.ts'),
                deletePanelConfirmation: resolve(__dirname, 'src/ts/myPanel/panel/ongoingPanels.ts'),
                deletePostModal: resolve(__dirname, 'src/ts/post/deletePostModal.ts'),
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
