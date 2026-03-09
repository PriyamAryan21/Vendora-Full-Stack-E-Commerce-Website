import { ImageDtoRes } from "./Image";

export interface CategoryResDto{
    id:number;
    name:string;
    image: ImageDtoRes | null;
}

export interface BrandResDto{
    id:number;
    name:string;
    image: ImageDtoRes | null;
}