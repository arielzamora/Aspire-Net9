const apiServer = process.env.services__apiservice__http__0 || 'http://localhost:5212';

console.log(`[Proxy] Routing /api requests to ApiService endpoint: ${apiServer}`);

module.exports = {
  '/api': {
    target: apiServer,
    secure: false,
    changeOrigin: true,
    pathRewrite: {
      '^/api': ''
    }
  }
};
