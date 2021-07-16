import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { QueryDesignerComponent } from './querydesigner.component';

describe('QueryDesignerComponent', () => {
  let component: QueryDesignerComponent;
  let fixture: ComponentFixture<QueryDesignerComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [QueryDesignerComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(QueryDesignerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
