export interface IMessage {
    id: number,
    senderId: string,
    receiverId: string,
    createdAt: string,
    isRead: boolean,
    content: string,
}
