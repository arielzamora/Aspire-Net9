import { Component, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';

interface Message {
  sender: 'user' | 'assistant';
  text: string;
  thinking?: string;
  timestamp: Date;
  thinkingTime?: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule, DatePipe],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  private http = inject(HttpClient);

  messages: Message[] = [
    {
      sender: 'assistant',
      text: '¡Hola! Soy tu asistente de Inteligencia Artificial local alimentado por .NET Aspire y DeepSeek-R1. Puedo leer tus archivos PDF y TXT en la carpeta `netAspire_Data` y responder a tus preguntas en base a ese contexto. ¿Qué te gustaría consultar hoy?',
      timestamp: new Date()
    }
  ];

  userInput: string = '';
  isLoading: boolean = false;

  sendMessage() {
    if (!this.userInput.trim() || this.isLoading) return;

    const query = this.userInput.trim();
    this.userInput = '';

    // Agregar mensaje del usuario
    this.messages.push({
      sender: 'user',
      text: query,
      timestamp: new Date()
    });

    this.isLoading = true;
    const startTime = Date.now();

    this.scrollToBottom();

    // Llamar al endpoint POST del ApiService
    this.http.post<{ answer: string }>(`/api/ask-my-docs?question=${encodeURIComponent(query)}`, null)
      .subscribe({
        next: (response) => {
          const duration = ((Date.now() - startTime) / 1000).toFixed(1);
          const parsed = this.parseResponse(response.answer || '');

          this.messages.push({
            sender: 'assistant',
            text: parsed.answer || (parsed.thinking ? 'Razonamiento completado sin respuesta adicional.' : 'No he obtenido respuesta.'),
            thinking: parsed.thinking,
            timestamp: new Date(),
            thinkingTime: `${duration}s`
          });
          this.isLoading = false;
          this.scrollToBottom();
        },
        error: (err) => {
          console.error(err);
          this.messages.push({
            sender: 'assistant',
            text: 'Ha ocurrido un error al comunicarse con la API de RAG. Por favor, verifica que Docker Desktop y el backend de Aspire estén ejecutándose correctamente.',
            timestamp: new Date()
          });
          this.isLoading = false;
          this.scrollToBottom();
        }
      });
  }

  private parseResponse(rawText: string): { thinking?: string, answer: string } {
    const thinkStart = rawText.indexOf('<think>');
    const thinkEnd = rawText.indexOf('</think>');

    if (thinkStart !== -1 && thinkEnd !== -1 && thinkEnd > thinkStart) {
      const thinking = rawText.substring(thinkStart + 7, thinkEnd).trim();
      const answer = rawText.substring(thinkEnd + 8).trim();
      return { thinking, answer };
    } else if (thinkStart !== -1 && thinkEnd === -1) {
      const thinking = rawText.substring(thinkStart + 7).trim();
      return { thinking, answer: '' };
    }

    return { answer: rawText };
  }

  private scrollToBottom() {
    setTimeout(() => {
      const chatContainer = document.getElementById('chat-messages');
      if (chatContainer) {
        chatContainer.scrollTop = chatContainer.scrollHeight;
      }
    }, 100);
  }
}
