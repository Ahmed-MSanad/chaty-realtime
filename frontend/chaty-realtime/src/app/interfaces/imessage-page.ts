import { IMessage } from './imessage.interface';
export interface IMessagePage {
    messages: IMessage[],
    hasMore: boolean,
    nextCursorCreatedAt: string | null,
    nextCursorId: number | null,
}
